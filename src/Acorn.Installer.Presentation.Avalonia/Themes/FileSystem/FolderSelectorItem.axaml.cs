using Acorns.Installer.Domain.Installation;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Acorn.Installer.Avalonia.Themes.FileSystem;

[PseudoClasses(UseMultiplePathsPseudoClassLabel)]
[TemplatePart(Name = RootBorderPartName, IsRequired = true, Type = typeof(Border))]
[TemplatePart(Name = ItemsControlPartName, IsRequired = true, Type = typeof(ItemsControl))]
internal sealed partial class FolderSelectorItem : TemplatedControl
{
    public const string UseMultiplePathsPseudoClassLabel = ":use-multiple-paths";
    public const string RootBorderPartName = "PART_RootBorder";
    public const string ItemsControlPartName = "PART_PathsItemsControl";

    public static readonly StyledProperty<FileSystemEntityType> FileSystemSelectorTypeProperty =
        AvaloniaProperty.Register<FolderSelectorItem, FileSystemEntityType>(nameof(FileSystemSelectorType), FileSystemEntityType.Directory);

    public static readonly StyledProperty<IRelayCommand<FileEntitySelectionResult>?> FileEntitySelectionResultCommandProperty =
        AvaloniaProperty.Register<FolderSelectorItem, IRelayCommand<FileEntitySelectionResult>?>(nameof(FileEntitySelectionResultCommand));

    public static readonly StyledProperty<IReadOnlyList<string>> SelectedPathsProperty =
        AvaloniaProperty.Register<FolderSelectorItem, IReadOnlyList<string>>(nameof(SelectedPaths), []);

    public static readonly StyledProperty<string> SelectedPathProperty =
        AvaloniaProperty.Register<FolderSelectorItem, string>(nameof(SelectedPath), string.Empty);

    public static readonly StyledProperty<bool> AllowMultiplePathsProperty =
        AvaloniaProperty.Register<FolderSelectorItem, bool>(nameof(AllowMultiplePaths), false);

    public static readonly StyledProperty<bool> AllowUserToAddPathOptionsProperty =
        AvaloniaProperty.Register<FolderSelectorItem, bool>(nameof(AllowUserToAddPathOptions), false);

    public static readonly StyledProperty<int> RequiredPathsProperty =
        AvaloniaProperty.Register<FolderSelectorItem, int>(nameof(RequiredPaths), 1, validate: paths => paths >= 0);

    public static readonly DirectProperty<FolderSelectorItem, Symbol> SelectorTypeDisplaySymbolProperty =
        AvaloniaProperty.RegisterDirect<FolderSelectorItem, Symbol>(nameof(SelectorTypeDisplaySymbol), o => o.SelectorTypeDisplaySymbol, unsetValue: Symbol.Folder);

    public static readonly DirectProperty<FolderSelectorItem, Thickness> FolderMarginProperty =
        AvaloniaProperty.RegisterDirect<FolderSelectorItem, Thickness>(nameof(FolderMargin), o => o.FolderMargin);

    public static readonly DirectProperty<FolderSelectorItem, ObservableCollection<PathEntry>> DisplayPathsProperty =
        AvaloniaProperty.RegisterDirect<FolderSelectorItem, ObservableCollection<PathEntry>>(nameof(DisplayPaths), o => o.DisplayPaths);
    public static readonly DirectProperty<FolderSelectorItem, CornerRadius> AddButtonCornerRadiusProperty =
        AvaloniaProperty.RegisterDirect<FolderSelectorItem, CornerRadius>(nameof(AddButtonCornerRadius), o => o.AddButtonCornerRadius);

    private bool _isSyncing;

    public FolderSelectorItem()
    {
        SelectPathForEntryCommand = new AsyncRelayCommand<PathEntry>(OpenDialogSelectorAsync);
        AddPathEntryCommand = new RelayCommand(AddPathEntry);
        RemovePathEntryCommand = new RelayCommand<PathEntry>(RemovePathEntry);
        RebuildDisplayPaths();
    }

    public FileSystemEntityType FileSystemSelectorType
    {
        get => GetValue(FileSystemSelectorTypeProperty);
        set => SetValue(FileSystemSelectorTypeProperty, value);
    }

    public IRelayCommand<FileEntitySelectionResult>? FileEntitySelectionResultCommand
    {
        get => GetValue(FileEntitySelectionResultCommandProperty);
        set => SetValue(FileEntitySelectionResultCommandProperty, value);
    }

    public IReadOnlyList<string> SelectedPaths
    {
        get => GetValue(SelectedPathsProperty);
        set => SetValue(SelectedPathsProperty, value);
    }

    public string SelectedPath
    {
        get => GetValue(SelectedPathProperty);
        set => SetValue(SelectedPathProperty, value);
    }

    public bool AllowMultiplePaths
    {
        get => GetValue(AllowMultiplePathsProperty);
        set => SetValue(AllowMultiplePathsProperty, value);
    }

    public bool AllowUserToAddPathOptions
    {
        get => GetValue(AllowUserToAddPathOptionsProperty);
        set => SetValue(AllowUserToAddPathOptionsProperty, value);
    }

    public int RequiredPaths
    {
        get => GetValue(RequiredPathsProperty);
        set => SetValue(RequiredPathsProperty, value);
    }

    public Symbol SelectorTypeDisplaySymbol
    {
        get;
        private set => SetAndRaise(SelectorTypeDisplaySymbolProperty, ref field, value);
    } = Symbol.Folder;

    public Thickness FolderMargin
    {
        get;
        private set => SetAndRaise(FolderMarginProperty, ref field, value);
    }
    public CornerRadius AddButtonCornerRadius
    {
        get;
        private set => SetAndRaise(AddButtonCornerRadiusProperty, ref field, value);
    }

    public ObservableCollection<PathEntry> DisplayPaths { get; } = [];

    public IAsyncRelayCommand<PathEntry> SelectPathForEntryCommand { get; }
    public IRelayCommand AddPathEntryCommand { get; }
    public IRelayCommand<PathEntry> RemovePathEntryCommand { get; }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if(change.Property == FileSystemSelectorTypeProperty)
        {
            var type = change.GetNewValue<FileSystemEntityType>();
            SelectorTypeDisplaySymbol = type switch {
                FileSystemEntityType.Directory => Symbol.Folder,
                FileSystemEntityType.File => Symbol.Document,
                _ => throw new InvalidOperationException($"Invalid {nameof(FileSystemEntityType)} enum used: {type}")
            };
        }
        else if(change.Property == CornerRadiusProperty)
        {
            var cornerRadius = change.GetNewValue<CornerRadius>();
            FolderMargin = new Thickness(cornerRadius.TopLeft / 2, 0);
            AddButtonCornerRadius = new CornerRadius(0, cornerRadius.TopLeft);
        }
        else if(change.Property == AllowMultiplePathsProperty)
        {
            var useMultiple = change.GetNewValue<bool>();
            if(!useMultiple)
            {
                SetCurrentValue(AllowMultiplePathsProperty, false);
            }
            PseudoClasses.Set(UseMultiplePathsPseudoClassLabel, useMultiple);
            RebuildDisplayPaths();
        }
        else if(change.Property == SelectedPathProperty && !_isSyncing)
        {
            RebuildDisplayPaths();
        }
        else if(change.Property == SelectedPathsProperty && !_isSyncing)
        {
            RebuildDisplayPaths();
        }
        else if(change.Property == AllowUserToAddPathOptionsProperty)
        {
            var userCanAddPaths = change.GetNewValue<bool>();
            SetCurrentValue(AllowMultiplePathsProperty, true);
        }
        else if(change.Property == RequiredPathsProperty)
        {
            RebuildDisplayPaths();
        }
    }

    private void RebuildDisplayPaths()
    {
        _isSyncing = true;
        try
        {
            DisplayPaths.Clear();

            if(AllowMultiplePaths)
            {
                var paths = (SelectedPaths.Count > 0 ? SelectedPaths : [SelectedPath]).ToList();
                if(paths.Count < RequiredPaths)
                {
                    paths.AddRange(Enumerable.Range(0, RequiredPaths - paths.Count).Select(_ => ""));
                }
                foreach(var p in paths)
                {
                    DisplayPaths.Add(CreateEntry(p));
                }
            }
            else
            {
                DisplayPaths.Add(CreateEntry(SelectedPath));
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private PathEntry CreateEntry(string initialPath)
    {
        var entry = new PathEntry(initialPath, SelectedPaths.Count >= RequiredPaths && AllowUserToAddPathOptions);
        entry.PropertyChanged += (_, args) => {
            if(args.PropertyName == nameof(PathEntry.Path))
            {
                SyncFromDisplayPaths();
            }
        };
        return entry;
    }

    private void SyncFromDisplayPaths()
    {
        if(_isSyncing)
            return;
        _isSyncing = true;
        try
        {
            var allPaths = DisplayPaths.Select(x => x.Path).ToList();
            SetCurrentValue(SelectedPathProperty, allPaths.FirstOrDefault() ?? string.Empty);

            if(AllowMultiplePaths)
            {
                SetCurrentValue(SelectedPathsProperty, allPaths);
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private void AddPathEntry()
    {
        if(!AllowMultiplePaths)
            return;
        DisplayPaths.Add(CreateEntry(string.Empty));
        if(DisplayPaths.Count > RequiredPaths)
        {
            foreach(var p in DisplayPaths)
            {
                p.AllowDeletion = true;
            }
        }
        SyncFromDisplayPaths();
    }

    private void RemovePathEntry(PathEntry? entry)
    {
        if(entry is null || DisplayPaths.Count <= 1 || DisplayPaths.Count <= RequiredPaths)
            return;
        DisplayPaths.Remove(entry);
        if(DisplayPaths.Count <= RequiredPaths)
        {
            foreach(var p in DisplayPaths.Take(RequiredPaths))
            {
                p.AllowDeletion = false;
            }
        }
        SyncFromDisplayPaths();
    }

    private async Task OpenDialogSelectorAsync(PathEntry? targetEntry)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if(topLevel is null)
        {
            ExecuteFileEntityCommand("Could not resolve TopLevel window to open the picker dialog.");
            return;
        }

        try
        {
            var documentsFolder = await topLevel.StorageProvider.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);

            if(FileSystemSelectorType is FileSystemEntityType.Directory)
            {
                var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions {
                    Title = "Select Folder",
                    SuggestedStartLocation = documentsFolder,
                    AllowMultiple = AllowMultiplePaths
                });

                if(folders?.Count > 0)
                {
                    ApplyPickedPaths(targetEntry, folders.Select(x => x.Path.LocalPath).ToList());
                    ExecuteFileEntityCommand(folders);
                }
            }
            else if(FileSystemSelectorType is FileSystemEntityType.File)
            {
                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions {
                    Title = "Select File",
                    SuggestedStartLocation = documentsFolder,
                    AllowMultiple = AllowMultiplePaths
                });

                if(files?.Count > 0)
                {
                    ApplyPickedPaths(targetEntry, files.Select(x => x.Path.LocalPath).ToList());
                    ExecuteFileEntityCommand(files);
                }
            }
        }
        catch(Exception ex) when(ex is not (OperationCanceledException or TaskCanceledException))
        {
            ExecuteFileEntityCommand(ex);
        }
    }
    private void ApplyPickedPaths(PathEntry? targetEntry, List<string> pickedPaths)
    {
        if(!AllowMultiplePaths || pickedPaths.Count == 1)
        {
            // Update the specific row that clicked the button
            targetEntry?.Path = pickedPaths[0];
        }
        else
        {
            // User multi-selected several items in the OS dialog at once
            SetCurrentValue(SelectedPathsProperty, pickedPaths);
            SetCurrentValue(SelectedPathProperty, pickedPaths[0]);
        }
    }
    private void ExecuteFileEntityCommand(FileEntitySelectionResult result)
    {
        if(FileEntitySelectionResultCommand?.CanExecute(result) == true)
        {
            FileEntitySelectionResultCommand.Execute(result);
        }
    }
    internal sealed partial class PathEntry(string path, bool allowDeletion) : ObservableObject
    {
        [ObservableProperty]
        public partial string Path { get; set; } = path;
        [ObservableProperty]
        public partial bool AllowDeletion { get; set; } = allowDeletion;
    }
}
internal readonly union FileEntitySelectionResult(IReadOnlyList<IStorageFolder>, IReadOnlyList<IStorageFile>, FileSystemSelectionError)
{
    public static implicit operator FileEntitySelectionResult(string message) => new(message);
    public static implicit operator FileEntitySelectionResult(Exception exception) => new(exception);
}
internal closed record FileSystemSelectionError
{
    public static implicit operator FileSystemSelectionError(string message) => new FileSystemSelectionMessageError(message);
    public static implicit operator FileSystemSelectionError(Exception exception) => new FileSystemSelectionExceptionError(exception);
}
internal sealed record FileSystemSelectionMessageError(string Message) : FileSystemSelectionError
{
    public static implicit operator FileSystemSelectionMessageError(string message) => new(message);
}
internal sealed record FileSystemSelectionExceptionError(Exception Exception) : FileSystemSelectionError
{
    public static implicit operator FileSystemSelectionExceptionError(Exception exception) => new(exception);

}