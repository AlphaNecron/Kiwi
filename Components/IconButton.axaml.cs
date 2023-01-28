using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Kiwi.Components;

public partial class IconButton : Button
{
    public IconButton()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}