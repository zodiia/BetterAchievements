using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record SameLine : Component {
    public override void Render(Context ctx) {
        ImGui.SameLine();
    }
}
