using System.Reactive;
using System.Windows.Input;
using Avalonia;
using Avalonia.Metadata;
using ReactiveUI;

namespace Kiwi.Components;

public partial class KiwiContentDialog
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<KiwiContentDialog, string>(nameof(Title));

    public static readonly StyledProperty<object> ContentProperty =
        AvaloniaProperty.Register<KiwiContentDialog, object>(nameof(Content));

    public static readonly StyledProperty<object> PrimaryButtonTextProperty =
        AvaloniaProperty.Register<KiwiContentDialog, object>(nameof(PrimaryButtonText));

    public static readonly DirectProperty<KiwiContentDialog, ICommand> PrimaryButtonCommandProperty =
        AvaloniaProperty.RegisterDirect<KiwiContentDialog, ICommand>(nameof(PrimaryButtonCommand),
            dialog => dialog.PrimaryButtonCommand, (dialog, command) => dialog.PrimaryButtonCommand = command,
            enableDataValidation: true);

    public static readonly StyledProperty<object> PrimaryButtonCommandParameterProperty =
        AvaloniaProperty.Register<KiwiContentDialog, object>(nameof(PrimaryButtonCommandParameter));

    public static readonly StyledProperty<object> SecondaryButtonTextProperty =
        AvaloniaProperty.Register<KiwiContentDialog, object>(nameof(SecondaryButtonText));

    public static readonly DirectProperty<KiwiContentDialog, ICommand> SecondaryButtonCommandProperty =
        AvaloniaProperty.RegisterDirect<KiwiContentDialog, ICommand>("SecondaryButtonCommand",
            dialog => dialog.SecondaryButtonCommand, (dialog, command) => dialog.SecondaryButtonCommand = command,
            enableDataValidation: true);

    public static readonly StyledProperty<object> SecondaryButtonCommandParameterProperty =
        AvaloniaProperty.Register<KiwiContentDialog, object>(nameof(SecondaryButtonCommandParameter));

    public static readonly DirectProperty<KiwiContentDialog, ICommand> CloseButtonCommandProperty =
        AvaloniaProperty.RegisterDirect<KiwiContentDialog, ICommand>("CloseButtonCommand",
            dialog => dialog.CloseButtonCommand, (dialog, command) => dialog.CloseButtonCommand = command,
            enableDataValidation: true);


    public static readonly StyledProperty<string> IconProperty =
        AvaloniaProperty.Register<KiwiContentDialog, string>(nameof(Icon));

    private ICommand _closeButtonCommand;

    private ICommand _primaryButtonCommand;

    private ICommand _secondaryButtonCommand;

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    [Content]
    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public object PrimaryButtonText
    {
        get => GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    public ICommand PrimaryButtonCommand
    {
        get => _primaryButtonCommand;
        set => SetAndRaise(PrimaryButtonCommandProperty, ref _primaryButtonCommand, value);
    }

    public object PrimaryButtonCommandParameter
    {
        get => GetValue(PrimaryButtonCommandParameterProperty);
        set => SetValue(PrimaryButtonCommandParameterProperty, value);
    }

    public object SecondaryButtonText
    {
        get => GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    public ICommand SecondaryButtonCommand
    {
        get => _secondaryButtonCommand;
        set => SetAndRaise(SecondaryButtonCommandProperty, ref _secondaryButtonCommand, value);
    }

    public object SecondaryButtonCommandParameter
    {
        get => GetValue(SecondaryButtonCommandParameterProperty);
        set => SetValue(SecondaryButtonCommandParameterProperty, value);
    }

    public ICommand CloseButtonCommand
    {
        get => _closeButtonCommand;
        set => SetAndRaise(CloseButtonCommandProperty, ref _closeButtonCommand, value);
    }

    public string Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public ReactiveCommand<Unit, Unit> DefaultCloseButtonCommand { get; }
}