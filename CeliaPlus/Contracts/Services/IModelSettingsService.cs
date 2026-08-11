using System.Collections.ObjectModel;
using CeliaPlus.Models;

namespace CeliaPlus.Contracts.Services;

internal interface IModelSettingsService
{
    ObservableCollection<ModelDefinition> Models { get; }
}
