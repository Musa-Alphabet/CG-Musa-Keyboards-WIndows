using Musa.Abstractions;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Musa.Components;

public class PersistenceProvider : IPersistenceProvider
{
    private readonly PeriodicTimer _saveTimer = new(TimeSpan.FromSeconds(1));
    private string _folder;
    private CachedPreference _lastValue = new CachedPreference();
    private object _syncRoot = new object();
    private int _isDirty;
    private CancellationTokenSource _cancellationTokenSource = new();

    private string _name = nameof(CachedPreference);
    private ManualResetEvent _exitEvent = new ManualResetEvent(false);

    private ConcurrentQueue<Action<CachedPreference>> _mutators = new();

    private bool _isDiposed = false;

    public CachedPreference LastValue { get => _lastValue with { }; }

    public PersistenceProvider()
    {
        _folder = System.IO.Path.Combine(AppContext.BaseDirectory, "cache");
        Task.Run(StartBackgroundSaver);
    }

    private async Task StartBackgroundSaver()
    {
        var token = _cancellationTokenSource.Token;
        try
        {
            if (token.IsCancellationRequested)
            {
                return;
            }

            while (await _saveTimer.WaitForNextTickAsync(token))
            {
                if (token.IsCancellationRequested)
                {
                    return;
                }
                if (_isDirty == 0)
                {
                    continue;
                }
                await SaveCurrentPreferences();
            }
        }
        catch
        {
            //ignore
        }
        finally
        {            
            _ = Task.Run(async () =>
            {
                await SaveCurrentPreferences();
                _exitEvent.Set();
            });
        }              
    }

    private async Task SaveCurrentPreferences()
    {
        if(_isDirty == 0){
            return;
        }

        SetDirty(0);
        var newState = LastValue;        

        while(_mutators.TryDequeue(out var action))
        {
            action(newState);
        }

        if(newState == _lastValue)
        {
            Debug.WriteLine("No change.");
            return;
        }

        _lastValue = newState;

        await TryAsync(() =>
        {
            var serialized = JsonSerializer.Serialize(newState, new JsonSerializerOptions(){TypeInfoResolver = PersistenceProviderSerializationContext.Default });


            var directory = new DirectoryInfo(_folder);
            lock (_syncRoot)
            {
                if (!directory.Exists)
                {
                    directory.Create();
                }
                File.WriteAllText(System.IO.Path.Combine(directory.FullName, _name), serialized);
            }
        });
    }

    public void Store(Action<CachedPreference> mutator)
    {
        if (_isDiposed)
        {
            return;
        }

        _mutators.Enqueue(mutator);
        SetDirty(1);
    }


    public CachedPreference? Load()
    {
        var filePath = System.IO.Path.Combine(_folder, _name);
        CachedPreference? data = null;

        Try(() =>
        {
            if (File.Exists(filePath))
            {
                var serialized = ReadData(filePath);
                data = JsonSerializer.Deserialize<CachedPreference>(serialized, new JsonSerializerOptions(){TypeInfoResolver = PersistenceProviderSerializationContext.Default });
            }
        });

        _lastValue = data ?? new();
        return data;
    }
    private void SetDirty(int value) => Interlocked.Exchange(ref _isDirty, value);

    private string ReadData(string filePath)
    {
        lock (_syncRoot)
        {
            return System.IO.File.ReadAllText(filePath);
        }
    }

    private Task TryAsync(Action action) => Task.Run(() => Try(action));

    private void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
        }
    }

    public void Dispose()
    {
        _isDiposed = true;
        _cancellationTokenSource.Cancel();
        _exitEvent.WaitOne();
        _saveTimer.Dispose();
    }
}