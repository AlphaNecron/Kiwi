using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft.Cache;
using Microsoft.Identity.Client;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace Kiwi.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private CancellationTokenSource _token = new();

    public LoginViewModel()
    {
        Username = "";
        Password = "";
        AuthenticateCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            var res = MLoginResult.UnknownError;
            await Task.Run(() =>
            {
                res = IsOffline
                    ? Provider.AuthOffline(Username)
                    : Provider.Authenticate(Username, Password);
            });
            await Provider.AuthenticateMojang.Handle(res);
        }, this.WhenAnyValue(vm => vm.Username, vm => vm.Password, vm => vm.IsOffline,
            (usr, pwd, offline) => usr.Length >= 3 && (offline || pwd.Length >= 6)));
        AuthenticateMicrosoftCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            try
            {
                var session = await Provider.MicrosoftAuth.LoginFromCache();
                await Provider.AuthenticateMicrosoft.Handle(session);
            }
            catch (Exception)
            {
                var session = await Provider.MicrosoftAuth.LoginFromOAuth();
                await Provider.AuthenticateMicrosoft.Handle(session);
            }
        });
    }

    [Reactive] public bool IsOffline { get; set; }

    [Reactive] public string Username { get; set; }

    [Reactive] public string Password { get; set; }

    public ReactiveCommand<Unit, Unit> AuthenticateCommand { get; }
    public ReactiveCommand<Unit, Unit> AuthenticateMicrosoftCommand { get; }
}