using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Layout;

public record Indent : ContainerComponent {
    public float Amount { get; init; } = 1.0f;
    public bool Scaled { get; init; } = true;
    public Func<bool> Condition { get; init; } = () => true;

    public override void Render(Context ctx) {
        using var indent = ImRaii.PushIndent(Amount, Scaled, Condition());
        base.Render(ctx);
    }
}
