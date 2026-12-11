using System;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public static class UserError
{
    public static string GetMessage(Exception exception, string fallback)
        => exception is IUserError userError ? userError.UserMessage : fallback;
}
