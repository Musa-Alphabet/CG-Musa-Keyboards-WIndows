using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using MsBox.Avalonia;
using Musa.Abstractions;
using Musa.Composition;
using Musa.ViewModels;
using Musa.Views;

namespace Musa
{
    public partial class App : Application
    {
        private Bootstrapper _bsp = new Bootstrapper();

        private bool _isN = false;

        public App()
        {
        }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private AutoResetEvent _mwh = new AutoResetEvent(false);

        private void CrMutex(object state)
        {
            var mutex = new Mutex(true, "fef1f998-3fbe-4cb1-a9bb-db642208ccb6", out _isN);
            _mwh.Set();
            Thread.Sleep(1000);
            _mwh.WaitOne();
            if (_isN)
            {
                mutex.ReleaseMutex();
            }            
        }

        public override void OnFrameworkInitializationCompleted()
        {
            IClassicDesktopStyleApplicationLifetime lt = null;
            if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime dlt)
            {
                ThreadPool.QueueUserWorkItem(CrMutex);
                _mwh.WaitOne();

                dlt.Exit += (s, e) => {
                    _mwh.Set();
                };

                if (!_isN)
                {
                    RunningAl(dlt);
                }
                else
                {
                    BindingPlugins.DataValidators.RemoveAt(0);

                    var splashViewModel = new SplashViewModel(
                        selectedInput => ShMain(dlt, selectedInput.Type),
                        _bsp._perProv
                    );
                    dlt.MainWindow = new SplashWindow()
                    {
                        DataContext = splashViewModel
                    };
                }
            }
            
            base.OnFrameworkInitializationCompleted();

            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                ShAl("Error", (args.ExceptionObject as Exception)?.Message ?? "Unknown error.");
            };

            Dispatcher.UIThread.UnhandledException += (sender, args) =>
            {
                ShAl("Error", args.Exception?.Message ?? "Unknown error.");
                args.Handled = true;
            };
        }

        private Task RunningAl(IClassicDesktopStyleApplicationLifetime lt)
                => ShAlA("Application Already Running", "An instance of the application is already running.", () => lt.Shutdown());

        private Task ShAl(string t, string txt)
            => ShAlA(t, txt, null);

        private async Task ShAlA(string t, string txt, Action? cb)
        {
            var messageBox = MessageBoxManager.GetMessageBoxStandard(t, txt);
            await messageBox.ShowAsync();
            cb?.Invoke();
        }

        private void ShMain(IClassicDesktopStyleApplicationLifetime lt, InputType selIn)
        {
            var mainWindow = new MainWindow(_bsp);
            lt.MainWindow = mainWindow;
            mainWindow.Show();

            var mainViewmodel = mainWindow.TDC;
            mainViewmodel.SelIn = mainViewmodel.InpTp.FirstOrDefault(t => t.Type == selIn);
            mainViewmodel.CanSt = true;

            try
            {
                foreach (var window in lt.Windows)
                {
                    if (window is not SplashWindow)
                    {
                        continue;
                    }

                    window.Hide();
                    Task.Run(async () => {
                        await Task.Delay(1000);
                        Dispatcher.UIThread.InvokeAsync(() => window.Close());
                    });
                    break;
                }                
            }
            catch (Exception ex)
            {
            }
        }
    }
}