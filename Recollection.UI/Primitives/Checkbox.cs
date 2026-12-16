using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Checkbox : Component {
    public required RefGetter<bool> Value { get; init; }
    public required string Key { get; init; }
    public string Label { get; set; } = "";
    public Func<bool>? MixedState { get; init; } = null;
    public Action? OnChange { get; init; } = null;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);

        Label += $"##{Key}";
    }

    public override void Render(Context _) {
        if (MixedState != null) {
            ImGuiP.PushItemFlag(ImGuiItemFlags.MixedValue, MixedState());
        }
        if (ImGui.Checkbox(Label, ref Value()) && OnChange != null) {
            OnChange();
        }
        if (MixedState != null) {
            ImGuiP.PushItemFlag(ImGuiItemFlags.MixedValue, false);
        }
    }
}
