using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using CmlLib.Core.Auth;

namespace Kiwi.Utils.Converters;

public class LoginResultConverter : IValueConverter
{
    private static readonly Dictionary<MLoginResult, string> ResultMap =
        new()
        {
            {
                MLoginResult.Success, "Logged in successfully"
            },
            {
                MLoginResult.BadRequest, "Invalid credentials"
            },
            {
                MLoginResult.UnknownError, "Unknown error"
            },
            {
                MLoginResult.NeedLogin, "Login is required"
            },
            {
                MLoginResult.WrongAccount, "Invalid account"
            },
            {
                MLoginResult.NoProfile, "This user does not own Minecraft"
            }
        };

    public static LoginResultConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is MLoginResult res ? ResultMap[res] : null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return null;
    }
}