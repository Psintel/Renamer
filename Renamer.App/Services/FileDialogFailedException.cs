using System;
using Renamer.App.Interfaces;

namespace Renamer.App.Services;

public sealed class FileDialogFailedException : Exception, IUserError
{
    public FileDialogFailedException(Exception innerException)
        : base("The file dialog failed.", innerException)
    {
    }

    public string UserMessage => "The file dialog could not be opened.";
}
