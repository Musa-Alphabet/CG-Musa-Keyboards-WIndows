using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Musa.Abstractions;
using Musa.Composition;
using Musa.Interop;
using Musa.ViewModels;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Musa.Views
{
    public partial class MainWindow : Window
    {

        private MainViewModel _tDc;

        public Bootstrapper _bst;

        public MainViewModel TDC
        {
            get => _tDc;
            set => _tDc = value;
        }

        public MainWindow() : this(new Bootstrapper())
        {
        }

        public MainWindow(Bootstrapper bt) :
            this(bt, cl => new MainViewModel(bt._prvSel, bt._perProv, cl))
        {
        }

        public MainWindow(Bootstrapper btstrp, Func<Action, MainViewModel> factory)
        {
            _bst = btstrp;
            InitializeComponent();
            var viewModel = factory(this.Close);
            DataContext = TDC = viewModel;
            this.PositionChanged += PCh;
        }

        private void PCh(object? sender, PixelPointEventArgs e)
        {
            if(CheckOB(e.Point.X, e.Point.Y))
            {
                return;
            }

            var pp = _bst._perProv;
            var lv = pp.LastValue;

            _bst._perProv.Store(c =>
            {
                c.WindowX = e.Point.X;
                c.WindowY = e.Point.Y;
            });
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            InitTE();
            this.LayoutUpdated += MainWindow_LayoutUpdated;
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs args)
        {
            if (args.Property == WindowStateProperty)
            {
                HandleWinSt(args.NewValue as WindowState?);
            }

            base.OnPropertyChanged(args);
        }


        protected void HandleWinSt(WindowState? state)
        {
            if (state == WindowState.Normal)
            {
                SetAT();
            }

            _bst._perProv.Store(s => s.WindowState = state == WindowState.Minimized ? CachedWindowState.Minimized : CachedWindowState.Normal);
        }

        protected override void OnOpened(EventArgs e)
        {
            
            base.OnOpened(e);
            LoadPrefs();
            SetAT();
        }

        private void SetAT()
        {
            if (WindowState == WindowState.Minimized)
            {
                return;
            }

            var platformHandle = this.TryGetPlatformHandle().Handle;
            WinApi.CurrentWindowHandle = platformHandle;
            IntPtr style = WinApi.GetWindowLongPtr(platformHandle, WinApi.GWL_EXSTYLE);
            style = new IntPtr(style.ToInt64() | WinApi.WS_EX_NOACTIVATE);
            WinApi.SetWindowLongPtr(platformHandle, WinApi.GWL_EXSTYLE, style);
        }

        private bool _invalidated = false;

        private void MainWindow_LayoutUpdated(object? sender, EventArgs e)
        {
            var grid = (LayoutGrid as Grid);

            if (!_invalidated)
            {
                grid.InvalidateMeasure();
                _invalidated = true;
                return;
            }
            
            _invalidated=false;
        }

        private void InitTE()
        {
            ((MainViewModel)DataContext).CurOp = OnCurOp;
            ((MainViewModel)DataContext).SetM = Mnmz;
        }

        private void Mnmz()
        {
            if(WindowState != WindowState.Minimized)
            {
                Debug.WriteLine("Setting minimized.");
                WindowState = WindowState.Minimized;
            }            
        }

        private void OnCurOp(TextOperation operation, string? text = null)
        {
            var editor = InputTextBox;

            switch (operation)
            {
                case TextOperation.InsertText:
                    if (text != null)
                    {
                        if (text is "\r" or "\n")
                        {
                            text = "\r\n";
                        }

                        editor.Document.Insert(editor.CaretOffset, text);

                        if (text == Environment.NewLine && editor.CaretOffset == editor.Document.TextLength)
                        {
                            editor.ScrollToLine(editor.Document.LineCount);
                            editor.ScrollToLine(editor.Document.LineCount);
                        }
                    }
                    break;
                case TextOperation.Backspace:
                    if (editor.CaretOffset > 0)
                    {
                        var o = editor.CaretOffset - 2;
                        var l = 2;

                        if (o < 0)
                        {
                            o++;
                            l--;
                        }

                        if (l == 1)
                        {
                            editor.Document.Remove(editor.CaretOffset - 1, 1);
                        }
                        else
                        {
                            var rem = editor.Document.GetText(o, l);

                            if (rem == "\r\n")
                            {
                                editor.Document.Remove(editor.CaretOffset - 2, 2);
                            }
                            else
                            {
                                editor.Document.Remove(editor.CaretOffset - 1, 1);
                            }
                        }
                    }
                    break;
                case TextOperation.ClearText:
                    editor.Clear();
                    break;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            var disposable = DataContext as IDisposable;
            
            disposable?.Dispose();
            _bst.Dispose();
        }

        private void LoadPrefs()
        {
            var prefs = _bst._perProv.LastValue;

            if(prefs == null)
            {
                return;
            }

            if(prefs.WindowX != null && prefs.WindowY != null)
            {
                Position = new PixelPoint(prefs.WindowX.Value, prefs.WindowY.Value);
                CheckB();
            }            

            if (prefs.WindowState != CachedWindowState.Normal)
            {
                Task.Run(() => Dispatcher.UIThread.InvokeAsync(()=> Mnmz()));
            }


            if (prefs.FontName != null)
            {
                ((MainViewModel)DataContext).SelFn = prefs.FontName;
            }            
        }

        private void CheckB()
        {
            if (!GetWA(out var workingArea))
            {
                return;
            }

            if (CheckOB(Position.X, Position.Y, workingArea))
            {
                Position = new PixelPoint(workingArea.Center.X, workingArea.Center.Y);
            }
        }

        private bool CheckOB(int x, int y)
            => GetWA(out var wa) && CheckOB(x, y, wa);

        private bool GetWA(out PixelRect wa)
        {
            var screen = Screens.ScreenFromWindow(this);
            if (screen == null)
            {
                wa = default;
                return false;
            }

            wa = screen.WorkingArea;
            return true;
        }

        private bool CheckOB(int x, int y, PixelRect wa)
            =>
            x + this.ClientSize.Width < 0
            || y + this.ClientSize.Height < 0
            || x > wa.Width
            || y > wa.Height;
    }
}