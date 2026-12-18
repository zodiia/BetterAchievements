using System.Numerics;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record ListBox : ContainerComponent {
    public required string Key { get; init; }
    public string Label { get; set; } = "";
    public Vector2 Size { get; init; } = default;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";

        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        using var listBox = ImRaii.ListBox(Label, Size);
        if (!listBox) return;

        base.Render(ctx);
    }
}
