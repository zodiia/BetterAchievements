using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Child : ContainerComponent {
    public required string Key { get; init; }
    public Vector2 Size { get; init; } = default;
    public bool Border { get; init; } = false;
    public ImGuiWindowFlags Flags { get; init; } = ImGuiWindowFlags.None;

    public override void Render(Context ctx) {
        using var child = ImRaii.Child(Key, Size, Border, Flags);
        if (!child) return;

        base.Render(ctx);
    }
}
