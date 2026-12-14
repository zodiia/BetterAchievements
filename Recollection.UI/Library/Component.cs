namespace Recollection.UI.Library;

public abstract record Component {
    public IReadOnlyList<Component> Children { get; init; } = [];

    public virtual void Init(Context ctx) {}

    public virtual void Render(Context ctx) {
        Children.RenderAll(ctx);
    }
}

public static class Extensions {
    public static void InitAll(this IReadOnlyList<Component> children, Context ctx) {
        foreach (var elem in children) elem.Init(ctx);
    }

    public static void RenderAll(this IReadOnlyList<Component> children, Context ctx) {
        foreach (var elem in children) elem.Render(ctx);
    }
}
