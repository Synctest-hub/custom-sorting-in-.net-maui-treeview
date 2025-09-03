# custom-sorting-in-.net-maui-treeview

This sample demonstrates how to do custom sorting in .NET MAUI TreeView (SfTreeView).

## Sample

```xaml

public class CustomSortComparer : IComparer<object>, INotifyPropertyChanged
{
    #region Private Fields
 
    private bool _descending = true;
    
    private SortType _sortType = SortType.Date;
    #endregion

    #region Public Properties

    public bool Descending
    {
        get => _descending;
        set { _descending = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Descending))); }
    }

    public SortType SortType
    {
        get => _sortType;
        set { _sortType = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SortType))); }
    }
    #endregion

    #region IComparer Implementation

    public int Compare(object? x, object? y)
    {
        if (x is FileManager xFile && y is FileManager yFile)
        {
            int result = 0;
            
            switch (SortType)
            {
                case SortType.Date:
                    result = DateTime.Compare(xFile.Date, yFile.Date);
                    break;
                case SortType.FileName:
                    result = string.Compare(xFile.ItemName, yFile.ItemName, StringComparison.OrdinalIgnoreCase);
                    break;
            }
            
            return Descending ? -result : result;
        }
        return 0;
    }
    #endregion
    

    public event PropertyChangedEventHandler? PropertyChanged;
    #endregion
}

```

## Requirements to run the demo

To run the demo, refer to [System Requirements for .NET MAUI](https://help.syncfusion.com/maui/system-requirements)

## Troubleshooting:
### Path too long exception

If you are facing path too long exception when building this example project, close Visual Studio and rename the repository to short and build the project.

## License

Syncfusion® has no liability for any damage or consequence that may arise from using or viewing the samples. The samples are for demonstrative purposes. If you choose to use or access the samples, you agree to not hold Syncfusion® liable, in any form, for any damage related to use, for accessing, or viewing the samples. By accessing, viewing, or seeing the samples, you acknowledge and agree Syncfusion®'s samples will not allow you seek injunctive relief in any form for any claim related to the sample. If you do not agree to this, do not view, access, utilize, or otherwise do anything with Syncfusion®'s samples.