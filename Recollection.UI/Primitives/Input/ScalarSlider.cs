using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record ScalarSlider<T> : Component where T : unmanaged, IBinaryNumber<T> {
    public required string Key { get; init; }
    public required RefGetter<T> Value { get; init; }
    public bool Vertical { get; init; } = false;
    public Vector2 VerticalSize { get; init; } = Vector2.Zero;
    public T Min { get; init; } = T.Zero;
    public T Max { get; init; } = T.One;
    public string Label { get; set; } = "";
    public string? Format { get; init; } = null;
    public ImGuiSliderFlags Flags { get; init; } = ImGuiSliderFlags.None;
    public Action? OnEdit { get; init; } = null;

    public override void Init(Context ctx) {
        if (Vertical && VerticalSize == Vector2.Zero) {
            ctx.Log.Warning("ScalarSlider is set to vertical mode but has no vertical size");
        }
        if (!Vertical && VerticalSize != Vector2.Zero) {
            ctx.Log.Warning("ScalarSlider is not set to vertical mode but has a vertical size");
        }
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";
    }

    public override void Render(Context ctx) {
        if (Vertical) {
            if (ImGui.VSliderScalar(Label, VerticalSize, ImGui.GetImGuiDataType<T>(), ref Value(), Min, Max, Format, Flags) && OnEdit != null) {
                OnEdit();
            }
        } else {
            if (ImGui.SliderScalar(Label, ref Value(), Min, Max, Format, Flags) && OnEdit != null) {
                OnEdit();
            }
        }
    }
}
