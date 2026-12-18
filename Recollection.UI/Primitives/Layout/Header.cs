using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Header : ContainerComponent {
    public string? Label { get; init; } = null;
    public RefGetter<bool>? Opened { get; init; } = null;
    public bool DefaultOpen { get; init; } = false;
    public ImGuiTreeNodeFlags AdditionalFlags { get; init; } = ImGuiTreeNodeFlags.None;

    private ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None;

    public override void Init(Context ctx) {
        if (Opened != null && DefaultOpen) {
            ctx.Log.Warning("Header cannot have an Opened value and also open by default");
        }
        if (DefaultOpen) flags |= ImGuiTreeNodeFlags.DefaultOpen;
        flags |= AdditionalFlags;
        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        using var header = Opened != null ? ImRaii.Header(Label, ref Opened(), flags) : ImRaii.Header(Label, flags);
        if (!header) return;
        base.Render(ctx);
    }
}
