using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Musa.Views.CustomTitleBars
{
    public partial class WindowsTitleBar : UserControl
    {
        private Button mnBtn;
        private Button mxBtn;
        private Path mxIcn;
        private ToolTip mxTT;
        private Button clBtn;
        private Image wIcn;

        private DockPanel tBar;
        private DockPanel tBg;
        private TextBlock sysCrTtl;
        private NativeMenuBar smMenBar;
        private NativeMenuBar defMenBar;

        public static readonly StyledProperty<bool> IsSeamlessProperty =
        AvaloniaProperty.Register<WindowsTitleBar, bool>(nameof(IsSeamless));

        public bool IsSeamless
        {
            get { return GetValue(IsSeamlessProperty); }
            set
            {
                SetValue(IsSeamlessProperty, value);
                if (tBg != null &&
                    sysCrTtl != null &&
                    smMenBar != null &&
                    defMenBar != null)
                {
                    tBg.IsVisible = IsSeamless ? false : true;
                    sysCrTtl.IsVisible = IsSeamless ? false : true;
                    smMenBar.IsVisible = IsSeamless ? true : false;
                    defMenBar.IsVisible = IsSeamless ? false : true;

                    if (IsSeamless == false)
                    {
                        tBar.Resources["SystemControlForegroundBaseHighBrush"] = new SolidColorBrush { Color = new Color(255, 0, 0, 0) };
                    }
                }
            }
        }

        public WindowsTitleBar()
        {
            this.InitializeComponent();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) == false)
            {
                this.IsVisible = false;
            }
            else
            {
                mnBtn = this.FindControl<Button>("MinimizeButton");
                mxBtn = this.FindControl<Button>("MaximizeButton");
                mxIcn = this.FindControl<Path>("MaximizeIcon");
                mxTT = this.FindControl<ToolTip>("MaximizeToolTip");
                clBtn = this.FindControl<Button>("CloseButton");
                wIcn = this.FindControl<Image>("WindowIcon");

                mnBtn.Click += MinWin;
                mxBtn.Click += MaxWin;
                clBtn.Click += ClWin;
                wIcn.DoubleTapped += ClWin;

                tBar = this.FindControl<DockPanel>("TitleBar");
                tBg = this.FindControl<DockPanel>("TitleBarBackground");
                sysCrTtl = this.FindControl<TextBlock>("SystemChromeTitle");
                smMenBar = this.FindControl<NativeMenuBar>("SeamlessMenuBar");
                defMenBar = this.FindControl<NativeMenuBar>("DefaultMenuBar");

                SubWinSt();
            }
        }

        private void ClWin(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Window hw = (Window)this.VisualRoot;
            hw.Close();
        }

        private void MaxWin(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Window hw = (Window)this.VisualRoot;

            if (hw.WindowState == WindowState.Normal)
            {
                hw.WindowState = WindowState.Maximized;
            }
            else
            {
                hw.WindowState = WindowState.Normal;
            }
        }

        private void MinWin(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Window hw = (Window)this.VisualRoot;
            hw.WindowState = WindowState.Minimized;
        }

        private async void SubWinSt()
        {
            Window hw = (Window)this.VisualRoot;

            while (hw == null)
            {
                hw = (Window)this.VisualRoot;
                await Task.Delay(50);
            }

            hw.GetObservable(Window.WindowStateProperty).Subscribe(s =>
            {
                if (s != WindowState.Maximized)
                {
                    mxIcn.Data = Geometry.Parse("M2048 2048v-2048h-2048v2048h2048zM1843 1843h-1638v-1638h1638v1638z");
                    hw.Padding = new Thickness(0, 0, 0, 0);
                    mxTT.Content = "Maximize";
                }
                if (s == WindowState.Maximized)
                {
                    mxIcn.Data = Geometry.Parse("M2048 1638h-410v410h-1638v-1638h410v-410h1638v1638zm-614-1024h-1229v1229h1229v-1229zm409-409h-1229v205h1024v1024h205v-1229z");
                    hw.Padding = new Thickness(7, 7, 7, 7);
                    mxTT.Content = "Restore Down";
                }
            });
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}