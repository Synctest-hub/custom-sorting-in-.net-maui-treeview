using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MAUITreeView;

#region File Manager Model
/// <summary>
/// Model class representing a file or folder in the TreeView hierarchy.
/// </summary>
public class FileManager : INotifyPropertyChanged
{
    #region Private Fields
    /// <summary>
    /// Private field to store the item name (file or folder name)
    /// </summary>
    private string? itemName;
    
    /// <summary>
    /// Private field to store the date modified value
    /// </summary>
    private DateTime date;
    
    /// <summary>
    /// Private field to store the collection of child files/folders
    /// </summary>
    private ObservableCollection<FileManager>? subFiles;
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the collection of child FileManager objects representing subfolders and files.
    /// This property enables the hierarchical structure of the TreeView by containing nested items.
    /// </summary>
    public ObservableCollection<FileManager>? SubFiles
    {
        get { return subFiles; }
        set
        {
            subFiles = value;
            RaisedOnPropertyChanged(nameof(SubFiles));
        }
    }

    /// <summary>
    /// Gets or sets the name of the file or folder item.
    /// This property is displayed as the primary text in the TreeView nodes.
    /// When changed, raises PropertyChanged event to update the UI display.
    /// </summary>
    public string? ItemName
    {
        get { return itemName; }
        set
        {
            itemName = value;
            RaisedOnPropertyChanged(nameof(ItemName));
        }
    }

    /// <summary>
    /// Gets or sets the modification date of the file or folder.
    /// This property is used for date-based sorting and is displayed in the date column.
    /// </summary>
    public DateTime Date
    {
        get { return date; }
        set
        {
            date = value;
            RaisedOnPropertyChanged(nameof(Date));
        }
    }
    #endregion

    #region INotifyPropertyChanged Implementation
    /// <summary>
    /// Event raised when a property value changes
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Raises the PropertyChanged event for the specified property name.
    /// This method notifies the UI that a property value has changed and the display should be updated.
    /// </summary>
    /// <param name="_propertyName">The name of the property that changed</param>
    public void RaisedOnPropertyChanged(string _propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(_propertyName));
        }
    }
    #endregion
}
#endregion
