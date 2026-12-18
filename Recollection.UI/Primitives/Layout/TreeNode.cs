using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record TreeNode : ContainerComponent {
    public required string Key { get; init; }
    public Func<bool>? Selected { get; init; } = null;
    public string Label { get; set; } = "";
    public bool Leaf { get; init; } = false;
    public bool DefaultOpen { get; init; } = false;
    public bool SpanAvailWidth { get; init; } = false;
    public bool SpanFullWidth { get; init; } = false;
    public bool OpenOnArrow { get; init; } = false;
    public Action? OnClick { get; init; } = null;

    public ImGuiTreeNodeFlags AdditionalFlags { get; set; } = ImGuiTreeNodeFlags.None;
    private ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";
        if (Leaf) flags |= ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;
        if (DefaultOpen) flags |= ImGuiTreeNodeFlags.DefaultOpen;
        if (SpanAvailWidth) flags |= ImGuiTreeNodeFlags.SpanAvailWidth;
        if (SpanFullWidth) flags |= ImGuiTreeNodeFlags.SpanFullWidth;
        if (OpenOnArrow) flags |= ImGuiTreeNodeFlags.OpenOnArrow;
        flags |= AdditionalFlags;
        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        var renderFlags = flags;
        if (Selected?.Invoke() == true) {
            renderFlags |= ImGuiTreeNodeFlags.Selected;
        }

        using var tree = ImRaii.TreeNode(Label, renderFlags);
        if (!tree) return;

        if (ImGui.IsItemClicked()) {
            OnClick?.Invoke();
        }
        base.Render(ctx);
    }
}
