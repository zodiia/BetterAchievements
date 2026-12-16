namespace Recollection.UI.Library;

public interface IComponent {
    void Init(Context ctx);
    void Render(Context ctx);
}

public abstract record Component : IComponent {
    public virtual void Init(Context ctx) { }
    public virtual void Render(Context ctx) { }
}

public interface IContainerComponent {
    IReadOnlyList<IComponent> Children { get; init; }
}

public abstract record ContainerComponent : Component, IContainerComponent {
    public IReadOnlyList<IComponent> Children { get; init; } = [];

    public override void Init(Context ctx) {
        Children.InitAll(ctx);
    }

    public override void Render(Context ctx) {
        Children.RenderAll(ctx);
    }
}

public static class Extensions {
    extension(IReadOnlyList<IComponent> children) {
        public void InitAll(Context ctx) {
            foreach (var elem in children) elem.Init(ctx);
        }

        public void RenderAll(Context ctx) {
            foreach (var elem in children) elem.Render(ctx);
        }
    }
}
