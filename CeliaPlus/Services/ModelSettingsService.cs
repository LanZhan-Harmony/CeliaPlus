using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using CeliaPlus.Contracts.Services;
using CeliaPlus.Models;

namespace CeliaPlus.Services;

internal sealed class ModelSettingsService : IModelSettingsService
{
    public ObservableCollection<ModelDefinition> Models { get; }

    public ModelSettingsService()
    {
        Models = ModelSettingsStore.Load();
        Models.CollectionChanged += Models_CollectionChanged;
        foreach (var model in Models)
        {
            model.PropertyChanged += Model_PropertyChanged;
        }
    }

    private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ModelDefinition.IsEnabled))
        {
            ModelSettingsStore.Save(Models);
        }
    }

    private void Models_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (var item in e.OldItems.OfType<ModelDefinition>())
            {
                item.PropertyChanged -= Model_PropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var item in e.NewItems.OfType<ModelDefinition>())
            {
                item.PropertyChanged += Model_PropertyChanged;
            }
        }

        ModelSettingsStore.Save(Models);
    }
}
