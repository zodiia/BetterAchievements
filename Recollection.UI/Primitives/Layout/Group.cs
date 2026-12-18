using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Group : ContainerComponent {
    public override void Render(Context ctx) {
        using var group = ImRaii.Group();
        if (!group.Alive) return; // TODO check if that's correct

        base.Render(ctx);
    }
}
