using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Recollection.UI.Windows.Views.Settings;

public static partial class SettingsComponents {
    public static void ButtonInput(ButtonSetting setting, Plugin plugin) {
        Label(setting);
        Description(setting);

        if (ImGui.Button(setting.ButtonLabel, new Vector2(ImGui.CalcItemWidth(), 0))) {
            setting.OnClick(plugin);
        }
    }
}

public record ButtonSetting : ISetting {
    public required string Name { get; init; }
    public string? Description { get; init; }
    public Func<Configuration, bool>? IsDisabled { get; init; }
    public required string ButtonLabel { get; init; }
    public required Action<Plugin> OnClick { get; init; }

    public bool IsChanged { get; set; } = false;
    public bool IsValid => true;

    public void Draw(Plugin plugin, Configuration draft) => SettingsComponents.ButtonInput(this, plugin);
    public void Load(Configuration draft) { }
    public void Apply(Configuration draft, Configuration configuration) { }
}
