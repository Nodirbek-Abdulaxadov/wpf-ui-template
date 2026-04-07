using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using wpf_ui_template.Models;
using wpf_ui_template.Services;
using Wpf.Ui.Abstractions.Controls;

namespace wpf_ui_template.ViewModels;

public partial class TodoViewModel : ObservableObject, INavigationAware
{
    private readonly ITodoService _todoService;
    private readonly List<TodoItem> _allItems = [];
    private bool _suppressAutoFilterApply;
    private bool _suppressPageSelectionSync;

    private const string FilterAll = "All";
    private const string FilterCompleted = "Completed";
    private const string FilterPending = "Pending";

    private const string SortCreatedNewest = "Created (Newest first)";
    private const string SortCreatedOldest = "Created (Oldest first)";
    private const string SortTitleAsc = "Title (A-Z)";
    private const string SortTitleDesc = "Title (Z-A)";

    public IReadOnlyList<string> StatusFilterOptions { get; } =
    [
        FilterAll,
        FilterCompleted,
        FilterPending
    ];

    public IReadOnlyList<string> SortOptions { get; } =
    [
        SortCreatedNewest,
        SortCreatedOldest,
        SortTitleAsc,
        SortTitleDesc
    ];

    public IReadOnlyList<int> PageSizeOptions { get; } = [5, 10, 20];

    [ObservableProperty]
    private ObservableCollection<TodoItem> _items = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdateSelectedTodoCommand))]
    [NotifyCanExecuteChangedFor(nameof(ToggleSelectedTodoCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedTodoCommand))]
    private TodoItem? _selectedItem;

    [ObservableProperty]
    private string _titleInput = string.Empty;

    [ObservableProperty]
    private string _descriptionInput = string.Empty;

    [ObservableProperty]
    private bool _isCompletedInput;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedStatusFilter = FilterAll;

    [ObservableProperty]
    private string _selectedSortOption = SortCreatedNewest;

    [ObservableProperty]
    private int _pageSize = 5;

    [ObservableProperty]
    private ObservableCollection<int> _pageNumbers = [1];

    [ObservableProperty]
    private int _selectedPage = 1;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
    private int _currentPage = 1;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
    private int _totalPages = 1;

    [ObservableProperty]
    private int _totalFilteredItems;

    [ObservableProperty]
    private string _pageIndicator = "Page 1 / 1";

    [ObservableProperty]
    private string _paginationSummary = "No todos found.";

    public TodoViewModel(ITodoService todoService)
    {
        _todoService = todoService;
        LoadTodos();
    }

    public Task OnNavigatedToAsync()
    {
        LoadTodos();
        return Task.CompletedTask;
    }

    public Task OnNavigatedFromAsync()
    {
        return Task.CompletedTask;
    }

    partial void OnSelectedItemChanged(TodoItem? value)
    {
        if (value is null)
        {
            TitleInput = string.Empty;
            DescriptionInput = string.Empty;
            IsCompletedInput = false;
            return;
        }

        TitleInput = value.Title;
        DescriptionInput = value.Description;
        IsCompletedInput = value.IsCompleted;
        StatusMessage = "Selected todo loaded into form.";
    }

    partial void OnSearchTextChanged(string value)
    {
        if (_suppressAutoFilterApply)
        {
            return;
        }

        ApplyFilteringAndPagination(resetPage: true);
    }

    partial void OnSelectedStatusFilterChanged(string value)
    {
        if (_suppressAutoFilterApply)
        {
            return;
        }

        ApplyFilteringAndPagination(resetPage: true);
    }

    partial void OnPageSizeChanged(int value)
    {
        if (_suppressAutoFilterApply)
        {
            return;
        }

        ApplyFilteringAndPagination(resetPage: true);
    }

    partial void OnSelectedSortOptionChanged(string value)
    {
        if (_suppressAutoFilterApply)
        {
            return;
        }

        ApplyFilteringAndPagination(resetPage: true);
    }

    partial void OnSelectedPageChanged(int value)
    {
        if (_suppressPageSelectionSync)
        {
            return;
        }

        if (value < 1 || value > TotalPages || value == CurrentPage)
        {
            return;
        }

        CurrentPage = value;
        ApplyFilteringAndPagination(resetPage: false);
    }

    [RelayCommand]
    private void AddTodo()
    {
        if (!CanSaveTitle())
        {
            StatusMessage = "Title is required.";
            return;
        }

        _todoService.Add(TitleInput.Trim(), DescriptionInput.Trim());

        LoadTodos();
        ClearForm();
        StatusMessage = "Todo added.";
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void UpdateSelectedTodo()
    {
        if (SelectedItem is null)
        {
            return;
        }

        if (!CanSaveTitle())
        {
            StatusMessage = "Title is required.";
            return;
        }

        TodoItem updated = new()
        {
            Id = SelectedItem.Id,
            Title = TitleInput.Trim(),
            Description = DescriptionInput.Trim(),
            IsCompleted = IsCompletedInput,
            CreatedAt = SelectedItem.CreatedAt
        };

        if (_todoService.Update(updated))
        {
            LoadTodos(updated.Id);
            StatusMessage = "Todo updated.";
            return;
        }

        StatusMessage = "Selected todo was not found.";
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void ToggleSelectedTodo()
    {
        if (SelectedItem is null)
        {
            return;
        }

        Guid selectedId = SelectedItem.Id;

        if (_todoService.Toggle(selectedId))
        {
            LoadTodos(selectedId);
            StatusMessage = "Todo completion state toggled.";
            return;
        }

        StatusMessage = "Selected todo was not found.";
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void DeleteSelectedTodo()
    {
        if (SelectedItem is null)
        {
            return;
        }

        Guid selectedId = SelectedItem.Id;

        if (_todoService.Delete(selectedId))
        {
            LoadTodos();
            ClearForm();
            StatusMessage = "Todo deleted.";
            return;
        }

        StatusMessage = "Selected todo was not found.";
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedItem = null;
        StatusMessage = "Editor cleared.";
    }

    [RelayCommand]
    private void ResetFilters()
    {
        _suppressAutoFilterApply = true;
        SearchText = string.Empty;
        SelectedStatusFilter = FilterAll;
        SelectedSortOption = SortCreatedNewest;
        PageSize = 5;
        _suppressAutoFilterApply = false;

        ApplyFilteringAndPagination(resetPage: true);
        StatusMessage = "Filters reset.";
    }

    [RelayCommand(CanExecute = nameof(CanGoPreviousPage))]
    private void PreviousPage()
    {
        if (!CanGoPreviousPage())
        {
            return;
        }

        CurrentPage--;
        ApplyFilteringAndPagination(resetPage: false);
    }

    [RelayCommand(CanExecute = nameof(CanGoNextPage))]
    private void NextPage()
    {
        if (!CanGoNextPage())
        {
            return;
        }

        CurrentPage++;
        ApplyFilteringAndPagination(resetPage: false);
    }

    private bool CanEditOrDelete()
    {
        return SelectedItem is not null;
    }

    private bool CanGoPreviousPage()
    {
        return CurrentPage > 1;
    }

    private bool CanGoNextPage()
    {
        return CurrentPage < TotalPages;
    }

    private bool CanSaveTitle()
    {
        return !string.IsNullOrWhiteSpace(TitleInput);
    }

    private void LoadTodos(Guid? keepSelectionId = null)
    {
        _allItems.Clear();
        _allItems.AddRange(_todoService.GetAll());

        ApplyFilteringAndPagination(resetPage: true, keepSelectionId);
    }

    private void ApplyFilteringAndPagination(bool resetPage, Guid? keepSelectionId = null)
    {
        IEnumerable<TodoItem> query = _allItems;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string term = SearchText.Trim();

            query = query.Where(
                x => x.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || x.Description.Contains(term, StringComparison.OrdinalIgnoreCase)
            );
        }

        query = SelectedStatusFilter switch
        {
            FilterCompleted => query.Where(x => x.IsCompleted),
            FilterPending => query.Where(x => !x.IsCompleted),
            _ => query
        };

        query = SelectedSortOption switch
        {
            SortCreatedOldest => query.OrderBy(x => x.CreatedAt),
            SortTitleAsc => query.OrderBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase),
            SortTitleDesc => query.OrderByDescending(x => x.Title, StringComparer.CurrentCultureIgnoreCase),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        List<TodoItem> filteredItems = query.ToList();

        TotalFilteredItems = filteredItems.Count;

        int normalizedPageSize = Math.Max(1, PageSize);
        TotalPages = Math.Max(1, (int)Math.Ceiling(TotalFilteredItems / (double)normalizedPageSize));

        if (resetPage)
        {
            CurrentPage = 1;
        }

        if (CurrentPage < 1)
        {
            CurrentPage = 1;
        }
        else if (CurrentPage > TotalPages)
        {
            CurrentPage = TotalPages;
        }

        int skip = (CurrentPage - 1) * normalizedPageSize;
        List<TodoItem> pageItems = filteredItems.Skip(skip).Take(normalizedPageSize).ToList();

        Items = new ObservableCollection<TodoItem>(pageItems);

        int from = pageItems.Count == 0 ? 0 : skip + 1;
        int to = skip + pageItems.Count;

        PaginationSummary = TotalFilteredItems == 0
            ? "No todos found."
            : $"Showing {from}-{to} of {TotalFilteredItems}";

        PageIndicator = $"Page {CurrentPage} / {TotalPages}";

        PageNumbers = new ObservableCollection<int>(Enumerable.Range(1, TotalPages));

        _suppressPageSelectionSync = true;
        SelectedPage = CurrentPage;
        _suppressPageSelectionSync = false;

        Guid? selectedId = keepSelectionId ?? SelectedItem?.Id;
        SelectedItem = selectedId.HasValue
            ? Items.FirstOrDefault(x => x.Id == selectedId.Value)
            : null;

        PreviousPageCommand.NotifyCanExecuteChanged();
        NextPageCommand.NotifyCanExecuteChanged();
    }
}