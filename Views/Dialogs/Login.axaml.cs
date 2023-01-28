using System;
using System.Diagnostics;
using System.Globalization;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft.Cache;
using Kiwi.Models;
using Kiwi.Utils.Converters;
using Kiwi.ViewModels;
using Microsoft.Identity.Client;
using ReactiveUI;

namespace Kiwi.Views.Dialogs;

public partial class LoginDialog : KiwiDialog<LoginViewModel>
{
    public LoginDialog()
    {
        this.WhenActivated(d =>
        {
            d(Provider.AuthenticateMojang.RegisterHandler(HandleLoginResult));
            d(Provider.DeviceCodeCallback.RegisterHandler(HandleDeviceCode));
            d(Provider.AuthenticateMicrosoft.RegisterHandler(HandleMicrosoftAuth));
        });
    }

    private async Task OnLoggedIn()
    {
        if (Provider.Session != null) await MainWindowViewModel.Authenticated.Handle(Provider.Session);
        if (Manager != null) await Provider.DialogManager.Clean();
    }

    private async Task HandleMicrosoftAuth(InteractionContext<JavaEditionSessionCache, Unit> ctx)
    {
        Provider.Session = ctx.Input.GameSession;
        Console.WriteLine(Provider.Session.Username);
        await OnLoggedIn();
        ctx.SetOutput(Unit.Default);
    }

    private async Task HandleDeviceCode(InteractionContext<DeviceCodeResult, Unit> ctx)
    {
        var code = ctx.Input;
        if (Manager != null)
            await Dispatcher.UIThread.InvokeAsync(async () =>
            {
                Hide();
                await new DeviceCodeDialog().WithCode(code).Show(Manager);
            });
        ctx.SetOutput(Unit.Default);
    }

    private async Task HandleLoginResult(InteractionContext<MLoginResult, Unit> ctx)
    {
        var res = ctx.Input;
        if (res == MLoginResult.Success)
            await OnLoggedIn();
        else if (Manager != null)
            await Manager.ShowError(LoginResultConverter.Instance
                .Convert(res, typeof(string), null, CultureInfo.CurrentCulture)
                ?.ToString() ?? string.Empty);
        ctx.SetOutput(Unit.Default);
    }
}