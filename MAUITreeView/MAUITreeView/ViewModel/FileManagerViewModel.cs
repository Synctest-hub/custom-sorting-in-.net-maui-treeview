using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MAUITreeView;

#region ViewModel
/// <summary>
/// ViewModel class that manages the data and commands for the TreeView file manager interface.
/// </summary>
public class FileManagerViewModel : INotifyPropertyChanged
{
    #region Private Fields
    /// <summary>
    /// Private field to store the collection of file manager nodes
    /// </summary>
    private ObservableCollection<FileManager>? fileManagerNodes;
    
    /// <summary>
    /// Private field to store the current sort direction (true = descending, false = ascending)
    /// </summary>
    private bool sortDescending = true;
    
    /// <summary>
    /// Private field to store the current sort type
    /// </summary>
    private SortType currentSortType = SortType.Date;
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets the collection of FileManager objects that represent the hierarchical file structure.
    /// </summary>
    public ObservableCollection<FileManager>? FileManagerNodes
    {
        get => fileManagerNodes;
        set { fileManagerNodes = value; OnPropertyChanged(nameof(FileManagerNodes)); }
    }

    /// <summary>
    /// Gets or sets the current sort direction for the TreeView.
    /// </summary>
    public bool SortDescending
    {
        get => sortDescending;
        set { sortDescending = value; OnPropertyChanged(nameof(SortDescending)); }
    }

    /// <summary>
    /// Gets or sets the custom sort comparer instance used by the TreeView.
    /// </summary>
    public CustomSortComparer? SortComparer { get; set; }
    
    /// <summary>
    /// Gets the current sort type to determine which column is being sorted
    /// </summary>
    public SortType CurrentSortType
    {
        get => currentSortType;
        private set 
        { 
            currentSortType = value; 
            OnPropertyChanged(nameof(CurrentSortType));
            OnPropertyChanged(nameof(FileNameArrowIcon));
            OnPropertyChanged(nameof(DateArrowIcon));
            OnPropertyChanged(nameof(IsFileNameSortActive));
            OnPropertyChanged(nameof(IsDateSortActive));
            OnPropertyChanged(nameof(FileNameArrowColor));
            OnPropertyChanged(nameof(DateArrowColor));
            OnPropertyChanged(nameof(FileNameArrowOpacity));
            OnPropertyChanged(nameof(DateArrowOpacity));
        }
    }
    
    /// <summary>
    /// Gets the arrow icon for the File Name column - always shows an arrow
    /// </summary>
    public string FileNameArrowIcon
    {
        get
        {
            if (CurrentSortType == SortType.FileName)
            {
                return SortDescending ? "\u2193" : "\u2191"; // ↓ or ↑ (active)
            }
            return "\u2195"; // ↕ (inactive - up/down arrow)
        }
    }
    
    /// <summary>
    /// Gets the arrow icon for the Date Modified column - always shows an arrow
    /// </summary>
    public string DateArrowIcon
    {
        get
        {
            if (CurrentSortType == SortType.Date)
            {
                return SortDescending ? "\u2193" : "\u2191"; // ↓ or ↑ (active)
            }
            return "\u2195"; // ↕ (inactive - up/down arrow)
        }
    }
    
    /// <summary>
    /// Gets whether the File Name column is currently active for sorting
    /// </summary>
    public bool IsFileNameSortActive => CurrentSortType == SortType.FileName;
    
    /// <summary>
    /// Gets whether the Date Modified column is currently active for sorting
    /// </summary>
    public bool IsDateSortActive => CurrentSortType == SortType.Date;
    
    /// <summary>
    /// Gets the text color for the File Name arrow icon based on active state
    /// </summary>
    public Color FileNameArrowColor => IsFileNameSortActive ? Colors.Black : Colors.Gray;
    
    /// <summary>
    /// Gets the text color for the Date Modified arrow icon based on active state
    /// </summary>
    public Color DateArrowColor => IsDateSortActive ? Colors.Black : Colors.Gray;
    
    /// <summary>
    /// Gets the opacity for the File Name arrow icon based on active state
    /// </summary>
    public double FileNameArrowOpacity => IsFileNameSortActive ? 1.0 : 0.5;
    
    /// <summary>
    /// Gets the opacity for the Date Modified arrow icon based on active state
    /// </summary>
    public double DateArrowOpacity => IsDateSortActive ? 1.0 : 0.5;
    #endregion

    #region Commands
    /// <summary>
    /// Command that toggles sorting by date when the "Date Modified" header is clicked.
    /// </summary>
    public ICommand ToggleDateSortCommand { get; }
    
    /// <summary>
    /// Command that toggles sorting by filename when the "File Name" header is clicked.
    /// </summary>
    public ICommand ToggleFileNameSortCommand { get; }
    #endregion

    #region Constructor
    /// <summary>
    /// Initializes a new instance of the FileManagerViewModel class.
    /// Sets up the sorting commands and generates the initial data source.
    /// </summary>
    public FileManagerViewModel()
    {
        ToggleDateSortCommand = new Command(ToggleDateSort);
        ToggleFileNameSortCommand = new Command(ToggleFileNameSort);
        this.GenerateSource();
    }
    #endregion

    #region Private Methods - Sort Commands
    /// <summary>
    /// Handles toggling of date-based sorting when the Date Modified header is clicked.
    /// If switching from filename sorting, resets to descending order.
    /// If already sorting by date, toggles between ascending and descending.
    /// Updates the SortComparer and triggers a UI refresh.
    /// </summary>
    private void ToggleDateSort()
    {
        if (CurrentSortType != SortType.Date)
        {
            SortDescending = true;
        }
        else
        {
            SortDescending = !SortDescending;
        }
        
        CurrentSortType = SortType.Date;
        
        if (SortComparer != null)
        {
            SortComparer.SortType = SortType.Date;
            SortComparer.Descending = SortDescending;
            OnPropertyChanged("SortRefresh");
        }
    }
    
    /// <summary>
    /// Handles toggling of filename-based sorting when the File Name header is clicked.
    /// If switching from date sorting, resets to ascending order.
    /// If already sorting by filename, toggles between ascending and descending.
    /// Updates the SortComparer and triggers a UI refresh.
    /// </summary>
    private void ToggleFileNameSort()
    {
        // If we're switching from date to filename, reset to ascending
        if (CurrentSortType != SortType.FileName)
        {
            SortDescending = false;
        }
        else
        {
            SortDescending = !SortDescending;
        }
        
        CurrentSortType = SortType.FileName;
        
        // Update the comparer instance
        if (SortComparer != null)
        {
            SortComparer.SortType = SortType.FileName;
            SortComparer.Descending = SortDescending;
            OnPropertyChanged("SortRefresh");
        }
    }
    #endregion

    #region Private Methods - Data Generation
    /// <summary>
    /// Generates the initial hierarchical file structure data for the TreeView.
    /// </summary>
    private void GenerateSource()
    {
        FileManagerNodes = new ObservableCollection<FileManager>
    {
        new FileManager
        {
            ItemName = "Work Projects",
            Date = DateTime.Now.AddDays(-7),
            SubFiles = new ObservableCollection<FileManager>
            {
                new FileManager { ItemName = "Resume.docx", Date = DateTime.Now.AddDays(-8) },
                new FileManager { ItemName = "ProjectProposal.pdf", Date = DateTime.Now.AddDays(-7) }
            }
        },
        new FileManager
        {
            ItemName = "Personal Photos",
            Date = DateTime.Now.AddDays(-9),
            SubFiles = new ObservableCollection<FileManager>
            {
                new FileManager { ItemName = "Vacation.jpg", Date = DateTime.Now.AddDays(-11) },
                new FileManager
                {
                    ItemName = "Events",
                    Date = DateTime.Now.AddDays(-9),
                    SubFiles = new ObservableCollection<FileManager>
                    {
                        new FileManager { ItemName = "Birthday.png", Date = DateTime.Now.AddDays(-10) },
                        new FileManager { ItemName = "Anniversary.png", Date = DateTime.Now.AddDays(-9) }
                    }
                }
            }
        },
        new FileManager
        {
            ItemName = "Podcasts",
            Date = DateTime.Now.AddDays(-15),
            SubFiles = new ObservableCollection<FileManager>
            {
                new FileManager { ItemName = "FavoriteEpisode.mp3", Date = DateTime.Now.AddDays(-15) }
            }
        },
        new FileManager
        {
            ItemName = "Training Videos",
            Date = DateTime.Now.AddDays(-18),
            SubFiles = new ObservableCollection<FileManager>
            {
                new FileManager { ItemName = "Tutorial.mp4", Date = DateTime.Now.AddDays(-19) },
                new FileManager { ItemName = "Highlights.mov", Date = DateTime.Now.AddDays(-18) }
            }
        },
        new FileManager
        {
            ItemName = "Downloads",
            Date = DateTime.Now,
            SubFiles = new ObservableCollection<FileManager>
            {
                new FileManager { ItemName = "Installer.exe", Date = DateTime.Now.AddDays(-1) },
                new FileManager { ItemName = "Notes.txt", Date = DateTime.Now }
            }
        }
    };
    }
    #endregion

    #region INotifyPropertyChanged Implementation
    /// <summary>
    /// Event raised when a property value changes
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    
    /// <summary>
    /// Raises the PropertyChanged event for the specified property name.
    /// This method is called whenever a property value changes to notify the UI of the change.
    /// </summary>
    /// <param name="prop">The name of the property that changed</param>
    private void OnPropertyChanged(string prop)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
    #endregion
}
#endregion
