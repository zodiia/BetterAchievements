using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record InvisibleButton : Component {
    public required string Key;
    public ImGuiButtonFlags Flags = ImGuiButtonFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
    }

    public override void Render(Context ctx) {
        var start = ImGui.GetCursorPos();
        Children.RenderAll(ctx);
        var end = ImGui.GetCursorPos();
        ImGui.SetCursorPos(start);
        ImGui.InvisibleButton(Key, end - start, Flags);
    }
}
