using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public record Radio<T> : Component {
    public required RefGetter<T> Value { get; init; }
    public required T ValueButton { get; init; }
    public required string Key { get; init; }
    public string Label { get; set; } = "";
    public Action? OnClick { get; init; } = null;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Label += $"##{Key}";
    }

    public override void Render(Context _) {
        if (ImGui.RadioButton(Label, ref Value(), ValueButton) && OnClick != null) {
            OnClick();
        }
    }
}
