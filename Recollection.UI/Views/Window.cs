using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Recollection.UI.Library;

namespace Recollection.UI.Views;

public abstract class UiWindow : Window {
    private readonly Context context;
    private IReadOnlyList<IComponent> tree;

    public UiWindow(
        IPluginLog log,
        IDalamudPlugin plugin,
        string title,
        ImGuiWindowFlags flags = ImGuiWindowFlags.None,
        bool forceMainWindow = false,
        WindowSizeConstraints? sizeConstraints = null) : base(title, flags, forceMainWindow) {
        context = new Context(log, plugin);
        if (sizeConstraints != null) {
            SizeConstraints = sizeConstraints;
        }
    }

    public void Init() {
        tree = GetTree();
        tree.InitAll(context);
    }

    public override void Draw() {
        if (tree.Count == 0) {
            context.Log.Warning($"Window {WindowName} has an empty render tree. Is Init() called?");
        }
        tree.RenderAll(context);
    }

    protected abstract IReadOnlyList<IComponent> GetTree();
}
