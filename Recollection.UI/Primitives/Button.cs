using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Button : Component {
    public required string Label;
    public required string Key;
    public bool Small = false;
    public Vector2 Size = default;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);

        if (Small && Size != default) {
            ctx.Log.Warning($"Button '{Key}' cannot be small and have a defined size");
        }

        if (Children.Count > 0) {
            ctx.Log.Warning($"Button '{Key}' cannot have children");
        }

        Label += $"##{Key}";
    }

    public override void Render(Context ctx) {
        if (Small) {
            ImGui.SmallButton(Label);
        } else {
            ImGui.Button(Label, Size);
        }
    }
}
