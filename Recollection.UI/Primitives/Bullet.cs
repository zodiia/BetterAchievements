using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Bullet : ContainerComponent {
    public override void Render(Context _) {
        ImGui.Bullet();
    }
}
