using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Row : ContainerComponent {
    public override void Render(Context ctx) {
        var idx = 0;
        foreach (var elem in Children) {
            elem.Render(ctx);
            if (idx++ >= 1) {
                ImGui.SameLine();
            }
        }
    }
}
