using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using RimKeeperModOrganizerAvalonia.Services;
using RimKeeperModOrganizerLib.Helpers;
using System.ComponentModel;
using System.IO;
using System.Linq;
namespace RimKeeperModOrganizerAvalonia.Controls;

public partial class UrlTextBox : UserControl, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public static readonly StyledProperty<string> HeaderProperty = AvaloniaProperty.Register<UrlTextBox, string>(nameof(Header), string.Empty);
    public string Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly StyledProperty<string> UrlTextProperty = AvaloniaProperty.Register<UrlTextBox, string>(nameof(UrlText), string.Empty, defaultBindingMode: BindingMode.TwoWay);
    public string UrlText
    {
        get => GetValue(UrlTextProperty);
        set => SetValue(UrlTextProperty, value);
    }

    public static readonly StyledProperty<bool> IsFileProperty = AvaloniaProperty.Register<UrlTextBox, bool>(nameof(IsFile), false);
    public bool IsFile
    {
        get => GetValue(IsFileProperty);
        set => SetValue(IsFileProperty, value);
    }

    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<UrlTextBox, bool>(nameof(IsReadOnly), false);
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public UrlTextBox()
    {
        UrlTextProperty.Changed.AddClassHandler<UrlTextBox>(OnUrlTextChanged);
        InitializeComponent();
    }

    private void OnUrlTextChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.NewValue is not string path) return;
    }

    private void Open_Directory_Click(object? sender, RoutedEventArgs e)
    {
        string? dir = Directory.Exists(UrlText)
            ? Path.GetFullPath(UrlText)
            : Path.GetDirectoryName(Path.GetFullPath(UrlText));
        if (string.IsNullOrEmpty(dir)) return;
        FileHelper.OpenLink(dir);
    }

    private async void Change_Click(object? sender, RoutedEventArgs e)
    {
        string? path = null;
        if (IsFile)
        {
            path = await StorageDialog.SaveFileDialog(
                title: Header,
                showOverwritePrompt: false,
                SuggestedFileName: Path.GetFileName(UrlText) ?? "",
                startLocation: Path.GetDirectoryName(Path.GetFullPath(UrlText))
            );
        }
        else
        {
            path = (await StorageDialog.OpenFolderDialog(
                title: Header,
                startLocation: Path.GetFullPath(UrlText)
            )).FirstOrDefault();
        }
        if (string.IsNullOrEmpty(path)) return;
        if (UrlText.Equals(path)) return;
        UrlText = FileHelper.NormalizeBaseDirectoryPath(path);
    }
}