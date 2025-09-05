using System.ComponentModel;

namespace MAUITreeView;

#region Enums
/// <summary>
/// Defines the available sort types for the TreeView sorting functionality.
/// </summary>
public enum SortType
{
    Date,

    FileName
}
#endregion

#region Custom Sort Comparer
/// <summary>
/// Custom comparer class that implements IComparer for sorting TreeView items by Date or FileName.
/// Supports both ascending and descending sort orders and implements INotifyPropertyChanged
/// </summary>
public class CustomSortComparer : IComparer<object>, INotifyPropertyChanged
{
    #region Private Fields
    /// <summary>
    /// Private field to store the sort direction
    /// </summary>
    private bool _descending = true;
    
    /// <summary>
    /// Private field to store the current sort type
    /// </summary>
    private SortType _sortType = SortType.Date;
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the sort direction. True for descending, false for ascending.
    /// When changed, raises PropertyChanged event to notify UI components.
    /// </summary>
    public bool Descending
    {
        get => _descending;
        set { _descending = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Descending))); }
    }
    
    /// <summary>
    /// Gets or sets the type of sorting (Date or FileName).
    /// When changed, raises PropertyChanged event to notify UI components.
    /// </summary>
    public SortType SortType
    {
        get => _sortType;
        set { _sortType = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SortType))); }
    }
    #endregion

    #region IComparer Implementation
    /// <summary>
    /// Compares two FileManager objects based on the current SortType and Descending properties.
    /// This method is called by the TreeView's sorting mechanism to determine the order of items.
    /// </summary>
    /// <param name="x">First FileManager object to compare</param>
    /// <param name="y">Second FileManager object to compare</param>
    /// <returns>
    /// A signed integer that indicates the relative values of x and y:
    /// - Less than 0: x is less than y
    /// - 0: x equals y  
    /// - Greater than 0: x is greater than y
    /// The result is negated if Descending is true to reverse the sort order.
    /// </returns>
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
    
    #region INotifyPropertyChanged Implementation
    /// <summary>
    /// Event raised when a property value changes
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    #endregion
}
#endregion
