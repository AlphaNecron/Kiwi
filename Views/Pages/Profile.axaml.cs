using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Kiwi.Models;
using Kiwi.ViewModels.Pages;

namespace Kiwi.Views.Pages;

public partial class PageProfile : KiwiControl<ProfileViewModel>
{
    public PageProfile()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}