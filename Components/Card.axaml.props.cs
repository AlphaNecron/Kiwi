using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Metadata;

namespace Kiwi.Components;

public partial class Card
{
    public static readonly StyledProperty<string> HeaderProperty =
        AvaloniaProperty.Register<Card, string>(nameof(Header));

    public static readonly StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<Card, string>(nameof(Description));

    public static readonly StyledProperty<object> IconProperty =
        AvaloniaProperty.Register<Card, object>(nameof(Icon));

    public static readonly StyledProperty<bool> NavigatesProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(Navigates));

    public static readonly StyledProperty<object> ActionButtonProperty =
        AvaloniaProperty.Register<Card, object>(nameof(ActionButton));

    public static readonly StyledProperty<bool> ExpandsProperty =
        AvaloniaProperty.Register<Card, bool>(nameof(Expands));
    
    public static readonly StyledProperty<object> ContentProperty =
        AvaloniaProperty.Register<Card, object>(nameof(Content));

    public static readonly DirectProperty<Card, bool> IsExpandedProperty =
        AvaloniaProperty.RegisterDirect<Card, bool>(nameof(IsExpanded), x => x.IsExpanded,
            (x, v) => x.IsExpanded = v);

    public static readonly StyledProperty<ICommand> NavigationCommandProperty =
        AvaloniaProperty.Register<Card, ICommand>(nameof(NavigationCommand));

    public string Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public object Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool Navigates
    {
        get => GetValue(NavigatesProperty);
        set => SetValue(NavigatesProperty, value);
    }

    public object ActionButton
    {
        get => GetValue(ActionButtonProperty);
        set => SetValue(ActionButtonProperty, value);
    }

    public bool Expands
    {
        get => GetValue(ExpandsProperty);
        set => SetValue(ExpandsProperty, value);
    }

    [Content]
    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetAndRaise(IsExpandedProperty, ref _isExpanded, value);
    }

    public ICommand NavigationCommand
    {
        get => GetValue(NavigationCommandProperty);
        set => SetValue(NavigationCommandProperty, value);
    }

    public static readonly RoutedEvent<RoutedEventArgs> NavigationRequestedEvent =
        RoutedEvent.Register<Card, RoutedEventArgs>(nameof(NavigationRequested),
            RoutingStrategies.Bubble);

    public event EventHandler<RoutedEventArgs> NavigationRequested
    {
        add => AddHandler(NavigationRequestedEvent, value);
        remove => RemoveHandler(NavigationRequestedEvent, value);
    }
}