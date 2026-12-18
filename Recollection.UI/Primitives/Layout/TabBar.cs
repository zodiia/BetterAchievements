using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record TabBar : ContainerComponent {
    public string? Label { get; init; } = null;
    public bool CloseWithMiddleMouse { get; init; } = false;
    public bool Reorderable { get; init; } = false;
    public ImGuiTabBarFlags AdditionalFlags { get; init; } = ImGuiTabBarFlags.None;

    private ImGuiTabBarFlags flags = ImGuiTabBarFlags.None;

    public override void Init(Context ctx) {
        if (!CloseWithMiddleMouse) flags |= ImGuiTabBarFlags.NoCloseWithMiddleMouseButton
        flags |= AdditionalFlags;

        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        using var bar = ImRaii.TabBar(Label, flags);
        if (!bar) return;

        base.Render(ctx);
    }
}
