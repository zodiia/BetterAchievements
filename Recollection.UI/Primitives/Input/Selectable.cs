using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record Selectable : Component {
    public required string Label { get; init; }
    public required Func<bool> Selected { get; init; }
    public ImGuiSelectableFlags Flags { get; init; } = ImGuiSelectableFlags.None;
    public Vector2 Size { get; init; } = default;
    public bool SetDefaultFocus { get; init; } = false;

    public override void Render(Context ctx) {
        ImGui.Selectable(Label, Selected(), Flags, Size);
        if (SetDefaultFocus && Selected()) {
            ImGui.SetItemDefaultFocus();
        }
    }
}
