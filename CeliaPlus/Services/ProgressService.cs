using System;
using CeliaPlus.Contracts.Services;

namespace CeliaPlus.Services;

internal sealed class ProgressService : IProgressService
{
    public bool IsActive { get; private set; }

    public event EventHandler? StateChanged;

    public void Start()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
