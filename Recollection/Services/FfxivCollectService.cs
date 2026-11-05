using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dalamud.Bindings.ImGui;
using Recollection.Data.Unlockable;

namespace Recollection.Services;

public sealed record ImportProgress {
    public List<uint>? Armoires { get; init; }
    public List<uint>? Bardings { get; init; }
    public List<uint>? Beasts { get; init; }
    public List<uint>? Cards { get; init; }
    public List<uint>? Fashions { get; init; }
    public List<uint>? FieldRecords { get; init; }
    public List<uint>? Frames { get; init; }
    public List<uint>? Hairstyles { get; init; }
    public List<uint>? Leves { get; init; }
    public List<uint>? Npcs { get; init; }
    public List<uint>? OccultRecords { get; init; }
    public List<uint>? Orchestrions { get; init; }
    public List<uint>? Outfits { get; init; }
    public List<uint>? Relics { get; init; }
    public List<uint>? Spells { get; init; }
    public List<uint>? SurveyRecords { get; init; }
}

public class FfxivCollectService(Plugin plugin) {
    private static readonly JsonSerializerOptions ExportJsonOptions = new() {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly CollectionsService collectionsService = plugin.CollectionsService;
    private readonly UnlockablesService unlockablesService = plugin.UnlockablesService;

    public void ExportProgress() {
        var progress = new ImportProgress {
            Bardings = UnlockedIds(UnlockableType.Barding),
            Cards = UnlockedIds(UnlockableType.TripleTriadCard),
            Fashions = UnlockedIds(UnlockableType.FashionAccessory),
            Frames = UnlockedIds(UnlockableType.FramersKit),
            Hairstyles = UnlockedIds(UnlockableType.Hairstyle),
            Leves = UnlockedIds(UnlockableType.Leve),
            Npcs = UnlockedIds(UnlockableType.TripleTriadNpc),
            OccultRecords = UnlockedIds(UnlockableType.OccultRecord),
            Orchestrions = UnlockedIds(UnlockableType.OrchestrionRoll),
            SurveyRecords = UnlockedIds(UnlockableType.SurveyRecord),
        };

        ImGui.SetClipboardText(JsonSerializer.Serialize(progress, ExportJsonOptions));
    }

    private List<uint> UnlockedIds(UnlockableType type) =>
        collectionsService.Categories(type)
                          .SelectMany(it => it.Items)
                          .Select(it => unlockablesService.GetUnlockable(type, it))
                          .Where(it => it.Unlocked)
                          .Select(it => it.Id)
                          .ToList();
}
