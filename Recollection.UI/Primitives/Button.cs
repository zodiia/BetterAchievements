using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public abstract record ButtonBase : Component {
    public required string Key { get; init; }

    public Action? OnClickLeft { get; init; } = null;
    public Action? OnRightClick { get; init; } = null;
    public Action? OnMiddleClick { get; init; } = null;
    public Action? OnClickDown { get; init; } = null;
    public Action? OnClickUp { get; init; } = null;
    public Action? OnHover { get; init; } = null;
    public Action? OnHoverStart { get; init; } = null;
    public Action? OnHoverEnd { get; init; } = null;

    private bool prevHovered;

    protected void CheckEvents(bool pressed) {
        if (pressed) {
            OnClickLeft?.Invoke();
        }
        if (OnRightClick != null && ImGui.IsItemClicked(ImGuiMouseButton.Right)) {
            OnRightClick.Invoke();
        }
        if (OnMiddleClick != null && ImGui.IsItemClicked(ImGuiMouseButton.Middle)) {
            OnMiddleClick.Invoke();
        }
        if (OnClickDown != null && ImGui.IsItemActivated()) {
            OnClickDown.Invoke();
        }
        if (OnClickUp != null && ImGui.IsItemDeactivated()) {
            OnClickUp.Invoke();
        }
        if (OnHover == null && OnHoverStart == null && OnHoverEnd == null) return;

        var hovered = ImGui.IsItemHovered();

        if (OnHover != null && hovered) {
            OnHover.Invoke();
        }
        if (OnHoverStart != null && hovered && !prevHovered) {
            OnHoverStart.Invoke();
        }
        if (OnHoverEnd != null && !hovered && prevHovered) {
            OnHoverEnd.Invoke();
        }
        prevHovered = hovered;
    }
}

public record Button : ButtonBase {
    public required string Label { get; set; }
    public bool Small { get; init; } = false;
    public Vector2 Size { get; init; } = default;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        if (Small && Size != default) {
            ctx.Log.Warning($"Button '{Key}' cannot be small and have a defined size");
        }
        Label += $"##{Key}";
    }

    public override void Render(Context ctx) {
        CheckEvents(Small ? ImGui.SmallButton(Label) : ImGui.Button(Label, Size));
    }
}

public record InvisibleButton : ButtonBase, IContainerComponent {
    public IReadOnlyList<IComponent> Children { get; init; } = [];
    public ImGuiButtonFlags Flags { get; init; } = ImGuiButtonFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        base.Init(ctx);
    }

    public override void Render(Context ctx) {
        var start = ImGui.GetCursorPos();
        base.Render(ctx);
        var end = ImGui.GetCursorPos();
        ImGui.SetCursorPos(start);
        CheckEvents(ImGui.InvisibleButton(Key, end - start, Flags));
    }
}

public record TabItemButton : ButtonBase {
    public required string Label { get; init; }
    public ImGuiTabItemFlags Flags { get; init; } = ImGuiTabItemFlags.None;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
    }

    public override void Render(Context ctx) {
        CheckEvents(ImGui.TabItemButton(Label, Flags));
    }
}

public record ImageButton : ButtonBase {
    public required ImTextureID TextureId { get; init; }
    public required Vector2 Size { get; init; }
    public Vector2 Uv0 { get; init; } = Vector2.Zero;
    public Vector2 Uv1 { get; init; } = Vector2.One;
    public Vector4 BgCol { get; init; } = Vector4.Zero;
    public Vector4 TintCol { get; init; } = Vector4.One;
    public int FramePadding { get; init; } = -1;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
    }

    public override void Render(Context ctx) {
        CheckEvents(ImGui.ImageButton(TextureId, Size, Uv0, Uv1, FramePadding, BgCol, TintCol));
    }
}

public record ColorButton : ButtonBase {
    public required Vector4 Color { get; init; }
    public string Tooltip { get; set; } = "";
    public ImGuiColorEditFlags Flags { get; init; } = ImGuiColorEditFlags.None;
    public Vector2 Size { get; init; } = default;

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Tooltip += $"##{Key}";
    }

    public override void Render(Context _) {
        ImGui.ColorButton(Tooltip, Color, Flags, Size);
    }
}
