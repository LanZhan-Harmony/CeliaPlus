using System;
using CeliaPlus.Contracts.Services;

namespace CeliaPlus.Services;

internal sealed class ProgressService : IProgressService
{
    private int _activeOperationCount;

    public bool IsActive => _activeOperationCount > 0;

    public event EventHandler? StateChanged;

    public void Start()
    {
        var wasActive = IsActive;
        _activeOperationCount++;
        if (!wasActive)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Stop()
    {
        if (_activeOperationCount == 0)
        {
            return;
        }

        _activeOperationCount--;
        if (!IsActive)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
