using System.ComponentModel;
using System.Linq;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.TreeView;

namespace MAUITreeView.Behaviors
{
    #region TreeView Sort Refresh Behavior
    /// <summary>
    /// Behavior class that manages sort refresh functionality for SfTreeView.
    /// </summary>
    public class TreeViewSortBehavior : Behavior<SfTreeView>
    {
        #region Private Fields
        /// <summary>
        /// Reference to the associated SfTreeView control
        /// </summary>
        private SfTreeView? _associatedObject;
        
        /// <summary>
        /// Reference to the FileManagerViewModel for event subscription
        /// </summary>
        private FileManagerViewModel? _viewModel;
        #endregion

        #region Behavior Lifecycle Methods
        /// <summary>
        /// Called when the behavior is attached to the SfTreeView.
        /// Sets up event subscriptions and initializes the connection between ViewModel and TreeView.
        /// </summary>
        /// <param name="bindable">The SfTreeView control this behavior is attached to</param>
        protected override void OnAttachedTo(SfTreeView bindable)
        {
            base.OnAttachedTo(bindable);
            _associatedObject = bindable;
            
            // Get ViewModel from BindingContext
            bindable.BindingContextChanged += OnBindingContextChanged;
            OnBindingContextChanged(bindable, EventArgs.Empty);
        }

        /// <summary>
        /// Called when the behavior is detached from the SfTreeView.
        /// Cleans up event subscriptions and releases references to prevent memory leaks.
        /// </summary>
        /// <param name="bindable">The SfTreeView control this behavior is detaching from</param>
        protected override void OnDetachingFrom(SfTreeView bindable)
        {
            base.OnDetachingFrom(bindable);
            
            bindable.BindingContextChanged -= OnBindingContextChanged;
            
            // Unsubscribe from ViewModel
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            }
            
            _associatedObject = null;
            _viewModel = null;
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Handles changes in the TreeView's BindingContext.
        /// When a new ViewModel is set, this method establishes the connection between the ViewModel
        /// and the CustomSortComparer, enabling dynamic sorting functionality.
        /// </summary>
        /// <param name="sender">The SfTreeView whose BindingContext changed</param>
        /// <param name="e">Event arguments (not used)</param>
        private void OnBindingContextChanged(object? sender, EventArgs e)
        {
            if (sender is SfTreeView treeView)
            {
                // Unsubscribe from old ViewModel
                if (_viewModel != null)
                {
                    _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
                }

                // Subscribe to new ViewModel and connect comparer
                _viewModel = treeView.BindingContext as FileManagerViewModel;
                if (_viewModel != null)
                {
                    _viewModel.PropertyChanged += OnViewModelPropertyChanged;
                    
                    // Connect the comparer from resources
                    var page = GetContentPage(treeView);
                    if (page?.Resources != null && page.Resources.ContainsKey("CustomSortComparer"))
                    {
                        var comparer = page.Resources["CustomSortComparer"] as CustomSortComparer;
                        if (comparer != null)
                        {
                            _viewModel.SortComparer = comparer;
                            comparer.Descending = _viewModel.SortDescending;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles property changes from the FileManagerViewModel.
        /// When the "SortRefresh" property change is detected, this method forces the TreeView
        /// to refresh its sorting by temporarily removing and re-adding the sort descriptor.
        /// </summary>
        /// <param name="sender">The FileManagerViewModel that raised the PropertyChanged event</param>
        /// <param name="e">PropertyChangedEventArgs containing the name of the changed property</param>
        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "SortRefresh" && _associatedObject != null)
            {
                // Force TreeView to refresh sorting by temporarily clearing and re-adding sort descriptors
                var sortDescriptor = _associatedObject.SortDescriptors.FirstOrDefault();
                if (sortDescriptor != null)
                {
                    _associatedObject.SortDescriptors.Clear();
                    _associatedObject.SortDescriptors.Add(sortDescriptor);
                }
            }
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Traverses up the visual tree to find the parent ContentPage.
        /// This method is used to access the page's resource dictionary where the
        /// CustomSortComparer is defined as a static resource.
        /// </summary>
        /// <param name="element">The starting element to search from</param>
        /// <returns>The parent ContentPage if found, otherwise null</returns>
        private ContentPage? GetContentPage(Element element)
        {
            Element? current = element;
            while (current != null)
            {
                if (current is ContentPage page)
                    return page;
                current = current.Parent;
            }
            return null;
        }
        #endregion
    }
    #endregion
}
