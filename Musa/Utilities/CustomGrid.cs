using Avalonia.Controls;
using Musa.Core;
using System.Collections.Specialized;
using Avalonia.Controls.Presenters;

namespace Musa.Utilities;

public class GridItemsPanel : Grid
{
    protected override void ChildrenChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        base.ChildrenChanged(sender, e);

        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            foreach (Control container in e.NewItems)
            {
                if (container is ContentPresenter cp)
                {
                    if (cp.Content is MusaCharMetadata md)
                    {
                        int row = md.Row;
                        int column = md.Col;
                        SetRow(cp, row);
                        SetColumn(cp, column);
                        if (md.RSpn != 1)
                        {
                            SetRowSpan(cp, md.RSpn);
                        }
                    }
                }
            }
        }
    }
}