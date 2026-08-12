using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Windows.Storage;

namespace CeliaPlus.Models;

internal static class ModelSettingsStore
{
    private const string ModelsSettingKey = "ModelNavigationItems";
    private const string LegacyHiddenItemsSettingKey = "IsHiddenItemsVisible";

    internal static ObservableCollection<ModelDefinition> Load()
    {
        var models = ModelCatalog.CreateDefault();
        var localSettings = ApplicationData.GetDefault().LocalSettings;
        ;
        var legacySetting = localSettings.Values.TryGetValue(
            LegacyHiddenItemsSettingKey,
            out var value
        )
            ? value
            : null;

        localSettings.Values.Remove(LegacyHiddenItemsSettingKey);

        if (legacySetting is bool isHiddenItemsVisible && isHiddenItemsVisible)
        {
            foreach (var model in models)
            {
                model.IsEnabled = true;
            }

            Save(models);
            return models;
        }

        if (localSettings.Values.TryGetValue(ModelsSettingKey, out var storedValue))
        {
            ApplyStoredSettings(models, storedValue);
        }

        return models;
    }

    internal static void Save(IEnumerable<ModelDefinition> models)
    {
        var storedModels = models
            .Select(model => new StoredModel { Key = model.Key, IsEnabled = model.IsEnabled })
            .ToList();
        var localSettings = ApplicationData.GetDefault().LocalSettings;
        localSettings.Values[ModelsSettingKey] = JsonSerializer.Serialize(
            storedModels,
            ModelSettingsJsonContext.Default.ListStoredModel
        );
    }

    private static void ApplyStoredSettings(
        ObservableCollection<ModelDefinition> models,
        object storedValue
    )
    {
        if (storedValue is not string json)
        {
            return;
        }

        List<StoredModel>? storedModels;
        try
        {
            storedModels = JsonSerializer.Deserialize(
                json,
                ModelSettingsJsonContext.Default.ListStoredModel
            );
        }
        catch (JsonException)
        {
            return;
        }

        if (storedModels is null)
        {
            return;
        }

        var modelsByKey = models.ToDictionary(model => model.Key);
        var orderedModels = new List<ModelDefinition>(models.Count);
        var seenKeys = new HashSet<string>();

        foreach (var storedModel in storedModels)
        {
            if (
                storedModel is null
                || storedModel.Key is null
                || !seenKeys.Add(storedModel.Key)
                || !modelsByKey.TryGetValue(storedModel.Key, out var model)
            )
            {
                continue;
            }

            model.IsEnabled = storedModel.IsEnabled;
            orderedModels.Add(model);
        }

        foreach (var model in models)
        {
            if (seenKeys.Add(model.Key))
            {
                orderedModels.Add(model);
            }
        }

        models.Clear();
        foreach (var model in orderedModels)
        {
            models.Add(model);
        }
    }
}

internal sealed class StoredModel
{
    public string? Key { get; set; }
    public bool IsEnabled { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(List<StoredModel>))]
internal partial class ModelSettingsJsonContext : JsonSerializerContext { }
