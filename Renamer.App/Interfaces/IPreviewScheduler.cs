using System;

namespace Renamer.App.Interfaces;

public interface IPreviewScheduler
{
    void Schedule(Action action);
}
