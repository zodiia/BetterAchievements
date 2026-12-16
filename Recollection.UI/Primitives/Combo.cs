using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Combo : ContainerComponent {
    public required string Key { get; init; }
    public string Label { get; set; } = "";
    public Func<string?>? PreviewValue { get; init; } = null;
    public ImGuiComboFlags Flags { get; init; } = ImGuiComboFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";

        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        using var display = ImRaii.Combo(Label, PreviewValue?.Invoke(), Flags);
        if (!display) return;

        base.Render(ctx);
    }
}
