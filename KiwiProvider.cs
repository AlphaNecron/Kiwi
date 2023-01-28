using System;
using System.Diagnostics;
using System.IO;
using System.Reactive;
using System.Threading.Tasks;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;
using CmlLib.Core.Auth.Microsoft.Cache;
using CmlLib.Core.Auth.Microsoft.MsalClient;
using CmlLib.Core.Downloader;
using CmlLib.Core.Version;
using DiscordRPC;
using Kiwi.Utils;
using Microsoft.Identity.Client;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using RestSharp;

namespace Kiwi;

public class KiwiProvider
{
    private readonly MLogin _mojangAuth;
    private IPublicClientApplication _authApp;

    internal Interaction<MLoginResult, Unit> AuthenticateMojang { get; } = new();
    internal Interaction<JavaEditionSessionCache, Unit> AuthenticateMicrosoft { get; } = new();
    internal Interaction<DeviceCodeResult, Unit> DeviceCodeCallback { get; } = new();
    internal CMLauncher Launcher { get; }
    internal PreferencesManager PreferencesManager { get; }

    internal DialogManager DialogManager { get; set; }

    public KiwiProvider(string clientId)
    {
        PreferencesManager = new PreferencesManager();
        Launcher = new CMLauncher(PreferencesManager.Preferences.MinecraftDirectory)
        {
            FileDownloader = new ParallelDownloader()
        };
        RpcClient = new DiscordRpcClient(clientId);
        Initialize("74137734-1c3e-420d-869f-9f6da5e96199");
        _mojangAuth = new MLogin();
        var s = _mojangAuth.ReadSessionCache();
        var r = _mojangAuth.Validate(s);
        if (r.IsSuccess)
        {
            Session = r.Session;
            return;
        }

        try
        {
            r = _mojangAuth.TryAutoLoginFromMojangLauncher();
            if (r.IsSuccess)
                Session = r.Session;
        }
        catch
        {
            InitRpc();
        }
    }

    internal DiscordRpcClient RpcClient { get; }
    internal MSession? Session { get; set; }
    internal JavaEditionLoginHandler MicrosoftAuth { get; private set; }

    internal async Task<Process> Launch(MVersion version)
    {
        return await Launcher.CreateProcessAsync(version, new MLaunchOption
        {
            GameLauncherName = "kiwi-launcher",
            GameLauncherVersion = "0.1.0",
            Session = Session,
            JavaPath = @"C:\Program Files (x86)\Minecraft Launcher\runtime\jre-legacy\windows-x64\jre-legacy",
            MaximumRamMb = PreferencesManager.Preferences.MemoryLimit
        }, checkAndDownload: false);
    }

    private async void Initialize(string cid)
    {
        _authApp = await MsalMinecraftLoginHelper.BuildApplicationWithCache(cid);
        MicrosoftAuth = new LoginHandlerBuilder().ForJavaEdition().WithMsalOAuth(_authApp, factory =>
            factory.CreateDeviceCodeApi(code =>
            {
                try
                {
                    DeviceCodeCallback.Handle(code).Subscribe();
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                }

                return Task.CompletedTask;
            })).Build();
    }

    private void InitRpc()
    {
        RpcClient.Initialize();
        RpcClient.SetPresence(new RichPresence
        {
            Details = "Free and open source Minecraft launcher",
            State = "Idle",
            Assets = new Assets
            {
                LargeImageKey = "kiwi",
                LargeImageText = "Kiwi Launcher v0.1.0"
            }
        });
    }

    internal MLoginResult Authenticate(string name, string pwd)
    {
        var r = _mojangAuth.Authenticate(name, pwd);
        return r.Result;
    }

    internal MLoginResult AuthOffline(string name)
    {
        if (name.Length < 3) return MLoginResult.WrongAccount;
        Session = MSession.GetOfflineSession(name);
        return MLoginResult.Success;
    }
}