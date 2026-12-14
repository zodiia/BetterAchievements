using System.Numerics;
using Dalamud.Bindings.ImGui;
using Recollection.UI.Library;

namespace Recollection.UI.Primitives;

public record Text : Component {
    public required string Content;

    public override void Init(Context ctx) {
        if (Children.Count > 0) {
            ctx.Log.Warning("Text cannot have children");
        }
    }

    public override void Render(Context ctx) {
        ImGui.Text(Content);
    }
}

public record TextWrapped : Text {
    public override void Render(Context _) {
        ImGui.TextWrapped(Content);
    }
}

public record TextColored : Text {
    public required Vector4 Color;

    public override void Render(Context ctx) {
        ImGui.TextColored(Color, Content);
    }
}

public record TextColoredWrapped : TextColored {
    public override void Render(Context ctx) {
        ImGui.TextColoredWrapped(Color, Content);
    }
}
