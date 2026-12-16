using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public delegate void TextInputOnCompletion(int cursorPos);

public delegate void TextInputOnHistory(ImGuiKey key);

public delegate void TextInputOnEdit();

public record TextInput : Component {
    public required string Key { get; init; }
    public required RefGetter<string> Value { get; init; }
    public string DefaultValue { get; init; } = "";
    public string Label { get; set; } = "";
    public string? Placeholder { get; init; } = null;
    public int MaxLength { get; init; } = 512;
    public Vector2 Size { get; init; } = Vector2.Zero;
    public ImGuiInputTextFlags Flags { get; set; } = ImGuiInputTextFlags.None;
    public bool Multiline { get; init; } = false;
    public TextInputOnCompletion? OnCompletion { get; init; } = null;
    public TextInputOnHistory? OnHistory { get; init; } = null;
    public TextInputOnEdit? OnEdit { get; init; } = null;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);

        Label += $"##{Key}";
        if (Multiline) {
            Flags |= (ImGuiInputTextFlags)ImGuiInputTextFlagsPrivate.Multiline;
        }
        if (OnCompletion != null) {
            Flags |= ImGuiInputTextFlags.CallbackCompletion;
        }
        if (OnHistory != null) {
            Flags |= ImGuiInputTextFlags.CallbackHistory;
        }
    }

    public override void Render(Context _) {
        if (ImGui.InputTextEx(Label, Placeholder, ref Value(), MaxLength, Size, Flags, DispatchEvent) && OnEdit != null) {
            OnEdit();
        }
    }

    private int DispatchEvent(ref ImGuiInputTextCallbackData data) {
        switch (data.EventFlag) {
            case ImGuiInputTextFlags.CallbackCompletion:
                OnCompletion?.Invoke(data.CursorPos);
                break;
            case ImGuiInputTextFlags.CallbackHistory:
                OnHistory?.Invoke(data.EventKey);
                break;
        }
        return 0;
    }
}
