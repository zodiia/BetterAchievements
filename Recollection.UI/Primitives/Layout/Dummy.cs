using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Dummy : Component {
    public Vector2 Size { get; init; } = default;

    public override void Render(Context ctx) {
        ImGui.Dummy(Size);
    }
}
