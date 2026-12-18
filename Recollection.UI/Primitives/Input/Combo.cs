using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives.Input;

public enum ComboSize {
    Largest,
    Large,
    Mask,
    Regular,
    Small,
}

public record Combo : ContainerComponent {
    public required string Key { get; init; }
    public string Label { get; set; } = "";
    public Func<string?>? PreviewValue { get; init; } = null;
    public ComboSize? Size { get; init; } = null;
    public ImGuiComboFlags AdditionalFlags { get; init; } = ImGuiComboFlags.None;

    private ImGuiComboFlags flags = ImGuiComboFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        if (Size != null) flags |= Size.ToFlag();
        flags |= AdditionalFlags;
        Label += $"##{Key}";
        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        using var display = ImRaii.Combo(Label, PreviewValue?.Invoke(), flags);
        if (!display) return;

        base.Render(ctx);
    }
}

public static class Extensions {
    extension(ComboSize? size) {
        public ImGuiComboFlags ToFlag() => size switch {
            ComboSize.Largest => ImGuiComboFlags.HeightLargest,
            ComboSize.Large => ImGuiComboFlags.HeightLarge,
            ComboSize.Mask => ImGuiComboFlags.HeightMask,
            ComboSize.Regular => ImGuiComboFlags.HeightRegular,
            ComboSize.Small => ImGuiComboFlags.HeightSmall,
            _ => ImGuiComboFlags.None
        };
    }
}
