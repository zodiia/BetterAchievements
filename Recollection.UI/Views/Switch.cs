using Recollection.UI.Library;

namespace Recollection.UI.Views;

public record Switch : Component {
    private readonly Dictionary<string, SwitchRoute> routePairs = new();

    public required IReadOnlyList<SwitchRoute> Routes { get; init; }
    public required Func<string> Opened { get; init; }

    public override void Init(Context ctx) {
        if (Routes.Count == 0) {
            ctx.Log.Warning("No routes defined in Switch, nothing will render");
        }

        foreach (var elem in Routes) {
            elem.Init(ctx);
            routePairs[elem.Key] = elem;
        }
    }

    public override void Render(Context ctx) {
        if (routePairs.TryGetValue(Opened(), out var route)) {
            route.Render(ctx);
        } else {
            ctx.Log.Warning($"Route {Opened()} does not exist in Switch, nothing will render");
        }
    }
}

public record SwitchRoute : ContainerComponent {
    public required string Key { get; init; }

    public override void Init(Context ctx) {
        ctx.CheckKeyDuplication(Key);
        Children.InitAll(ctx);
    }

    public override void Render(Context ctx) {
        Children.RenderAll(ctx);
    }
}
