using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace Recollection.UI.Library;

public class Context(IPluginLog log, IDalamudPlugin plugin) {
    public readonly HashSet<string> KeySet = new();
    public readonly Stack<string> Path = new();
    public readonly IPluginLog Log = log;
    public readonly IDalamudPlugin Plugin = plugin;

    public void CheckKeyDuplication(string key) {
        if (!KeySet.Add(key)) {
            Log.Warning($"Key '{key}' is duplicated, events will be broken");
        }
    }

    public void UsePalette(ColorPalette palette) {
        // TODO
    }
}
