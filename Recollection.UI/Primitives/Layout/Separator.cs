using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Separator : Component {
    public ImGuiSeparatorFlags Flags { get; init; } = ImGuiSeparatorFlags.None;

    public override void Render(Context ctx) {
        ImGuiP.SeparatorEx(Flags);
    }
}
