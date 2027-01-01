using StardewModdingAPI;

namespace ValleyOpus.Framework;

/// <summary>The Generic Mod Config Menu page (doc 16 §15), when GMCM is installed; config.json works without it.</summary>
internal static class ConfigMenu
{
    public static void Register(IModHelper helper, IManifest manifest)
    {
        IGenericModConfigMenuApi? gmcm = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (gmcm is null)
            return;
        gmcm.Register(manifest, reset: () => ModServices.Config = new ModConfig(), save: () => helper.WriteConfig(ModServices.Config));
        gmcm.AddKeybind(manifest, () => ModServices.Config.CodexKey, v => ModServices.Config.CodexKey = v, () => ModServices.T("config.codex-key"), () => ModServices.T("config.codex-key.desc"));
        gmcm.AddBoolOption(manifest, () => ModServices.Config.ShowOverlay, v => ModServices.Config.ShowOverlay = v, () => ModServices.T("config.overlay"), () => ModServices.T("config.overlay.desc"));
        gmcm.AddTextOption(manifest, () => ModServices.Config.Toasts, v => ModServices.Config.Toasts = v, () => ModServices.T("config.toasts"), () => ModServices.T("config.toasts.desc"), new[] { "All", "FirstOnly", "None" });
        gmcm.AddTextOption(manifest, () => ModServices.Config.ElementRow, v => ModServices.Config.ElementRow = v, () => ModServices.T("config.element-row"), () => ModServices.T("config.element-row.desc"), new[] { "Always", "WithLens", "Never" });
        gmcm.AddNumberOption(manifest, () => ModServices.Config.DecomposeTimePercent, v => ModServices.Config.DecomposeTimePercent = v, () => ModServices.T("config.decompose-time"), () => ModServices.T("config.decompose-time.desc"), 10, 300, 10, v => v + "%");
        gmcm.AddBoolOption(manifest, () => ModServices.Config.Verbose, v => ModServices.Config.Verbose = ModServices.Log.Verbose = v, () => ModServices.T("config.verbose"), () => ModServices.T("config.verbose.desc"));
    }
}

/// <summary>The subset of GMCM's API we use (copied signatures, as GMCM's docs recommend).</summary>
public interface IGenericModConfigMenuApi
{
    void Register(IManifest mod, Action reset, Action save, bool titleScreenOnly = false);

    void AddBoolOption(IManifest mod, Func<bool> getValue, Action<bool> setValue, Func<string> name, Func<string>? tooltip = null, string? fieldId = null);

    void AddNumberOption(IManifest mod, Func<int> getValue, Action<int> setValue, Func<string> name, Func<string>? tooltip = null, int? min = null, int? max = null, int? interval = null, Func<int, string>? formatValue = null, string? fieldId = null);

    void AddTextOption(IManifest mod, Func<string> getValue, Action<string> setValue, Func<string> name, Func<string>? tooltip = null, string[]? allowedValues = null, Func<string, string>? formatAllowedValue = null, string? fieldId = null);

    void AddKeybind(IManifest mod, Func<SButton> getValue, Action<SButton> setValue, Func<string> name, Func<string>? tooltip = null, string? fieldId = null);
}
