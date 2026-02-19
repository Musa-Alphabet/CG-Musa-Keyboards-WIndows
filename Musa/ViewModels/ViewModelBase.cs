using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Musa.ViewModels
{
    public class ViewModelBase : ObservableObject
    {
        protected bool NdDsp(Action c)
        {
            if (c == null)
            {
                throw new ArgumentNullException(nameof(c));
            }

            if (!Dispatcher.UIThread.CheckAccess())
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(c);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}