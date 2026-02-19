using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Musa.Interop;
using static Musa.Components.KeyboardSink;

namespace Musa.Components;

public class KeyProxy : IDisposable
{
    private Timer? _timer;
    private object _lock = new ();
    private bool _disposed;

    private const int _max = 200;

    private IEnumerable<KeyEvent> e = [];

    public bool AddKey(Keys key, bool r)
    {
        if (_disposed)
        {
            return false;
        }

        var a = !r;
        lock (_lock)
        {
            
            if (r)
            {
                foreach (var e in e.Where(e => e.Key == key && !e.Rel))
                {
                    e.Cl = false;
                    a = true;
                }
            }

            if (a)
            {
                e = e.Append(new KeyEvent(key, r, Stopwatch.StartNew()));
            }

            if (_timer == null)
            {
                Init(_max);
            }
        }

        return a;
    }

    public void Clear(Keys key)
    {
        lock (_lock)
        {
            Rem(key);
        }
    }

    public void Flush()
    {
        lock (_lock)
        {
            Reset(null);
            var es = e;
            e = [];

            foreach (var e in es)
            {
                Send(e);
            }
        }
    }

    private void Send(Keys key, bool off)
    {
        var i = Generate(key, off);
        KeyboardSink.Send(i);
    }

    private KeyboardSink.Input Generate(Keys key, bool off)
    {
        var input = new Input();
        input.U.ki.time = 0;
        input.U.ki.dwExtraInfo = (nint)MusaConstants.Id;
        input.type = IK;

        input.U.ki.dwFlags = off ? RL : KD;
        input.U.ki.wVk = (ushort)key;

        return input;
    }


    private void Rem(Keys key)
    {
        var f = e.FirstOrDefault();
        if (f == null)
        {
            return;
        }

        e = e.Where(e => e.Key != key || !e.Cl).ToList();
        var n = e.FirstOrDefault();

        if (n != f)
        {
            Reset(n);
        }
    }

    private void Reset(KeyEvent? e)
    {
        Set(e?.Elapsed?.ElapsedMilliseconds);
    }

    private void Send(KeyEvent? e)
    {
        if (_disposed || e == null)
        {
            return;
        }

        Send(e.Key, e.Rel);
    }

    private void Set(long? e)
    {
        if (_disposed)
        {
            return;
        }

        if (e == null)
        {
            if (_timer != null)
            {
                _timer.Dispose();
            }
            _timer = null;
            return;
        }

        if (e > int.MaxValue)
        {
            e = int.MaxValue;
        }

        var rem = _max - (int)e.Value;
        if (rem < 0)
        {
            rem = 0;
        }

        Init(rem);
    }

    private void Init(int rem)
    {
        _timer ??= new Timer(Elapsed);
        _timer.Change(rem, Timeout.Infinite);
    }

    private void Elapsed(object? state)
    {
        lock (_lock)
        {
            var n = e.FirstOrDefault();
            e = e.Skip(1).ToList();

            Send(n);
            n = e.FirstOrDefault();
            Reset(n);
        }
    }

    private class KeyEvent
    {
        public Keys Key;
        public Stopwatch Elapsed;
        public bool Rel;
        public bool Cl;

        public KeyEvent(Keys key, bool r, Stopwatch e)
        {
            Key = key;
            Elapsed = e;
            Rel = r;
            Cl = !r;
        }
    }

    public void Dispose()
    {
        _disposed = true;
        _timer?.Dispose();
    }

    ~KeyProxy()
        => Dispose();
}