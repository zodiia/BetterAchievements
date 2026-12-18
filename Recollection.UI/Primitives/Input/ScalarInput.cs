using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record ScalarInput<T> : Component where T : unmanaged, IBinaryNumber<T> {
    public required string Key { get; init; }
    public required RefGetter<T> Value { get; init; }
    public T Step { get; init; } = T.Zero;
    public T StepFast { get; init; } = T.Zero;
    public string Label { get; set; } = "";
    public string? Format { get; init; } = null;
    public ImGuiInputTextFlags Flags { get; init; } = ImGuiInputTextFlags.None;
    public Action? OnEdit { get; init; } = null;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";
    }

    public override void Render(Context ctx) {
        if (ImGui.InputScalar(Label, ref Value(), Step, StepFast, Format, Flags) && OnEdit != null) {
            OnEdit();
        }
    }
}
