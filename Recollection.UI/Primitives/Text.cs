using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Text : Component {
    public required string Content { get; init; }
    public bool AlignTextToFramePadding { get; init; } = false;

    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.Text(Content);
    }
}

public record TextWrapped : Text {
    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.TextWrapped(Content);
    }
}

public record TextColored : Text {
    public required Vector4 Color { get; init; }

    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.TextColored(Color, Content);
    }
}

public record TextColoredWrapped : TextColored {
    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.TextColoredWrapped(Color, Content);
    }
}

public record LabelText : Text {
    public required string Label { get; init; }

    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.LabelText(Label, Content);
    }
}

public record BulletText : Text {
    public override void Render(Context _) {
        if (AlignTextToFramePadding) ImGui.AlignTextToFramePadding();
        ImGui.BulletText(Content);
    }
}
