using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record ScalarDrag<T> : Component where T : unmanaged, IBinaryNumber<T> {
    public required string Key { get; init; }
    public required RefGetter<T> Value { get; init; }
    public float Speed { get; init; } = 0.001f;
    public T Min { get; init; } = T.Zero;
    public T Max { get; init; } = T.One;
    public string Label { get; set; } = "";
    public string? Format { get; init; } = null;
    public ImGuiSliderFlags Flags { get; init; } = ImGuiSliderFlags.None;
    public Action? OnEdit { get; init; } = null;

    public override void Init(Context ctx) {
        if (Speed <= 0.0f) {
            ctx.Log.Warning("ScalarDrag has a Speed value of zero or less");
        }
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";
    }

    public override void Render(Context ctx) {
        if (ImGui.DragScalar(Label, ref Value(), Speed, Min, Max, Format, Flags) && OnEdit != null) {
            OnEdit();
        }
    }
}
