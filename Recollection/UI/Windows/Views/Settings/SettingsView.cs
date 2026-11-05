using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Recollection.Data;
using Recollection.UI.Component;
using Recollection.UI.State;

namespace Recollection.UI.Windows.Views.Settings;

public class SettingsView : IView {
    private const float SaveButtonHeightEm = 2.5f;

    private readonly Plugin plugin;
    private readonly UnlockablesState unlockables;
    private readonly Configuration draft;
    private readonly SettingsSection[] sections = [
        new("Display settings", [
            new FloatSetting<float> {
                Name = "Progress bars size in collections",
                Description = "Must be between 1.0 and 5.0.",
                Validator = it => it is >= 1.0f and <= 5.0f,
                Getter = it => it.ProgressBarHeight,
                Setter = (it, value) => it.ProgressBarHeight = value,
            },
            new FloatSetting<float> {
                Name = "Progress bars size in the sidebar",
                Description = "Must be between 0.0 and 1.0. Setting it to 0 would disable them.",
                Validator = it => it is >= 0.0f and <= 1.0f,
                Getter = it => it.SidebarProgressBarHeight,
                Setter = (it, value) => it.SidebarProgressBarHeight = value,
            },
            new FloatSetting<float> {
                Name = "UI density",
                Description = "Must be between 0.2 and 2.0. Changing this value will make padding between some elements smaller or bigger.",
                Validator = it => it is >= 0.2f and <= 2.0f,
                Getter = it => it.UiDensity,
                Setter = (it, value) => it.UiDensity = value,
            }
        ]),
        new("UI preferences", [
            new EnumSetting<TieredAchievementDisplay> {
                Name = "Tiered achievements display preference",
                ValueName = ConfigEnumsExtensions.DisplayName,
                ValueDescription = ConfigEnumsExtensions.DisplayDescription,
                Getter = it => it.TieredAchievementDisplay,
                Setter = (it, value) => it.TieredAchievementDisplay = value,
            },
            new BooleanSetting {
                Name = "Never hide progress bars",
                Description = """
                              By default, progress bars are hidden under certain conditions, like when the progress is 100%. Turn this on to disable that behavior.
                              Note: this does not affect the "Tiered achievements display preference" option.
                              """,
                Getter = it => it.NeverHideProgressBars,
                Setter = (it, value) => it.NeverHideProgressBars = value,
            },
            new BooleanSetting {
                Name = "Disable roman numerals",
                Description = """
                              Replaces the roman numerals (I, IV, XIV, ...) for achievement levels.
                              Note: this does not currently replace them in achievement names directly.
                              """,
                Getter = it => it.DisableRomanNumerals,
                Setter = (it, value) => it.DisableRomanNumerals = value,
            }
        ]),
        new("Filters", [
            new EnumSetting<UnlockStatusFilter> {
                Name = "Filter by unlock status",
                ValueName = ConfigEnumsExtensions.DisplayName,
                ValueDescription = ConfigEnumsExtensions.DisplayDescription,
                Getter = it => it.UnlockStatusFilter,
                Setter = (it, value) => it.UnlockStatusFilter = value,
            },
            new EnumSetting<ContainsRewardsFilter> {
                Name = "Filter by reward type",
                Description = "Feature coming soon!",
                IsDisabled = _ => true,
                ValueName = ConfigEnumsExtensions.DisplayName,
                Getter = it => it.ContainsRewardsFilter,
                Setter = (it, value) => it.ContainsRewardsFilter = value,
            },
            new EnumSetting<RankedFilter> {
                Name = "Filter items counting towards leaderboards",
                Description = "Currently only applies to achievements.",
                ValueName = ConfigEnumsExtensions.DisplayName,
                ValueDescription = ConfigEnumsExtensions.DisplayDescription,
                Getter = it => it.RankedFilter,
                Setter = (it, value) => it.RankedFilter = value,
            },
            new EnumSetting<AreaFilter> {
                Name = "Filter by area",
                Description = "This feature is still a work in progress, and therefore is not implemented for everything yet.",
                ValueName = ConfigEnumsExtensions.DisplayName,
                ValueDescription = ConfigEnumsExtensions.DisplayDescription,
                Getter = it => it.AreaFilter,
                Setter = (it, value) => it.AreaFilter = value,
            },
            new EnumSetting<ProgressionFilter> {
                Name = "Filter by story progression",
                Description = "This feature is still a work in progress, and therefore is not implemented for everything yet.",
                ValueName = ConfigEnumsExtensions.DisplayName,
                ValueDescription = ConfigEnumsExtensions.DisplayDescription,
                Getter = it => it.ProgressionFilter,
                Setter = (it, value) => it.ProgressionFilter = value,
            },
        ]),
        new("Sorting options", [
            new EnumSetting<SortBy> {
                Name = "Sorting order",
                ValueName = ConfigEnumsExtensions.DisplayName,
                Getter = it => it.SortBy,
                Setter = (it, value) => it.SortBy = value,
            },
        ]),
        new("Other settings", [
            new BooleanSetting {
                Name = "Display IDs",
                Description = "Only useful for development!",
                Getter = it => it.DisplayIds,
                Setter = (it, value) => it.DisplayIds = value,
            },
            new ButtonSetting {
                Name = "Export progress to FFXIV Collect",
                Description = """
                              Copies to your clipboard your progress in a format that can be imported inside of FFXIV Collect.
                              To do that, log into your character, then go to "Import progress" and paste that text into the big "Import JSON" text box.
                              """,
                ButtonLabel = "Export",
                OnClick = it => it.FfxivCollectService.ExportProgress(),
            }
        ]),
    ];

    public SettingsView(Plugin plugin, UnlockablesState unlockables) {
        this.plugin = plugin;
        this.unlockables = unlockables;
        draft = plugin.Configuration.Clone();

        foreach (var section in sections) {
            foreach (var setting in section.Settings) {
                setting.Load(draft);
            }
        }
    }

    private bool HasValidationErrors() {
        foreach (var section in sections) {
            foreach (var setting in section.Settings) {
                if (!setting.IsValid) return true;
            }
        }

        return false;
    }

    private void Save() {
        foreach (var section in sections) {
            foreach (var setting in section.Settings) {
                setting.Apply(draft, plugin.Configuration);
                setting.IsChanged = false;
            }
        }

        plugin.Configuration.Save();
        unlockables.ApplyFilters();
    }

    public void Draw() {
        var ySize = ImGui.GetContentRegionAvail().Y;
        using var mainContent = ImRaii.Child("MainContent", ImGui.GetContentRegionAvail() with { Y = ySize }, true, ImGuiWindowFlags.AlwaysUseWindowPadding);
        if (!mainContent) return;

        var saveButtonHeight = UiSize.Em(SaveButtonHeightEm);
        var sectionsHeight = ImGui.GetContentRegionAvail().Y - saveButtonHeight - ImGui.GetStyle().ItemSpacing.Y;

        using (var sectionsChild = ImRaii.Child("SettingsSections", ImGui.GetContentRegionAvail() with { Y = sectionsHeight })) {
            if (sectionsChild) {
                ImGui.Dummy(new(0, UiSize.Em(0.5f)));

                foreach (var section in sections) {
                    SettingsComponents.Section(plugin, section, draft);
                }
            }
        }

        if (SettingsComponents.SaveButton(HasValidationErrors(), saveButtonHeight)) {
            Save();
        }
    }
}
