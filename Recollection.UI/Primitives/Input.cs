using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record TextInput : Component {
    public required string Key;
    public string DefaultValue { get; init; } = "";
    public string Label { get; set; } = "";
    public string Placeholder { get; init; } = "";
    public int MaxLength { get; init; } = 512;
    public Vector2 Size { get; init; } = Vector2.Zero;
    public ImGuiInputTextFlags Flags { get; set; } = ImGuiInputTextFlags.None;
    public bool Multiline { get; init; } = false;

    /// <summary>Called when Tab is pressed</summary>
    /// <param name="text">Current input text</param>
    /// <param name="cursorPos">Cursor position</param>
    /// <returns>The new input text, or <c>null</c> to leave it unchanged</returns>
    public Func<string, int, string?>? OnCompletion { get; init; } = null;

    /// <summary>Called when the Up or Down arrow is pressed</summary>
    /// <param name="up"><c>true</c> if up was pressed, <c>false</c> if down was</param>
    /// <returns>The new input text, or <c>null</c> to leave it unchanged</returns>
    public Func<bool, string?>? OnHistory { get; init; } = null;

    /// <summary>Called when the text has changed</summary>
    /// <param name="text">The new input text</param>
    /// <returns>The text to replace it with, or <c>null</c> to keep it</returns>
    public Func<string, string?>? OnEdit { get; init; } = null;

    private string buffer = "";

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);

        buffer = DefaultValue;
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
        if (ImGui.InputTextEx(Label, Placeholder, ref buffer, MaxLength, Size, Flags, DispatchEvent)) {
            var newValue = OnEdit?.Invoke(buffer);
            if (newValue != null) buffer = newValue;
        }
    }

    private int DispatchEvent(ref ImGuiInputTextCallbackData data) {
        switch (data.EventFlag) {
            case ImGuiInputTextFlags.CallbackCompletion:
                OnEvent(ref data, OnCompletion?.Invoke(Encoding.UTF8.GetString(data.BufTextSpan), data.CursorPos));
                break;
            case ImGuiInputTextFlags.CallbackHistory:
                OnEvent(ref data, OnHistory?.Invoke(data.EventKey == ImGuiKey.UpArrow));
                break;
        }
        return 0;
    }

    private static void OnEvent(ref ImGuiInputTextCallbackData data, string? returnValue) {
        if (returnValue == null) return;
        data.DeleteChars(0, data.BufTextLen);
        data.InsertChars(0, returnValue);
    }
}

// public record ScalarInput : Component {
//     public override void Render(Context ctx) {
//         ImGuiNative.Scalar
//     }
// }
