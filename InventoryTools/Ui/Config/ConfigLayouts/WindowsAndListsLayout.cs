using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class WindowsAndListsLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("windows-lists", "창 및 목록",
            Section("레이아웃",
                Paragraph("각 창의 배치를 설정합니다."),
                Setting<CraftWindowLayoutSetting>("제작 창"),
                Setting<FiltersWindowLayoutSetting>("아이템 창"),
                Setting<ShowFiltersTabSetting>(),
                Setting<CompendiumRowHeightSetting>("도감 행 높이")),
            Section("자동 전환",
                Paragraph("강조 표시가 켜져 있을 때 다른 목록으로 이동하면 강조 대상도 바꿀지 설정합니다."),
                Setting<SwitchFiltersAutomaticallySetting>(),
                Setting<SwitchCraftListsAutomaticallySetting>()),
            Section("Esc로 닫지 않기",
                Paragraph("Esc를 눌러도 열어 둘 창을 선택합니다."),
                Setting<CraftWindowIgnoreEscapeSetting>("제작 창"),
                Setting<FiltersWindowIgnoreEscapeSetting>("아이템 창"),
                Setting<ItemWindowIgnoreEscapeSetting>("아이템 정보 창"),
                Setting<FilterWindowIgnoreEscapeSetting>("목록 창"))
        );
    }
}