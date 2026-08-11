using System;

namespace CeliaPlus.Contracts.Services;

internal interface IProgressService
{
    bool IsActive { get; }

    event EventHandler? StateChanged;

    void Start();

    void Stop();
}
