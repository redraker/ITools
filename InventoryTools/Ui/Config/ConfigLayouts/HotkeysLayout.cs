using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HotkeysLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("hotkeys", "단축키",
            Section("창 열기 및 닫기",
                Paragraph("마우스를 올린 대상과 관계없이 사용할 수 있습니다."),
                Setting<HotKeyListsWindowSetting>("목록"),
                Setting<HotkeyCraftWindowSetting>("제작"),
                Setting<HotkeyConfigWindowSetting>("설정"),
                Setting<HotkeyMobWindowSetting>("몬스터"),
                Setting<HotkeyDutiesWindowSetting>("임무"),
                Setting<HotkeyAirshipWindowSetting>("비공정"),
                Setting<HotkeySubmarinesWindowSetting>("잠수함"),
                Setting<HotkeyRetainerTasksWindowSetting>("집사 수행")),
            Section("아이템에 마우스를 올렸을 때",
                Paragraph("커서 아래에 있는 아이템에 단축키 동작을 적용합니다."),
                Setting<HotkeyMoreInfoSetting>("상세 정보"),
                Setting<HotkeyOpenItemLogSetting>("해당 아이템의 수첩"),
                Setting<HotkeyOpenCraftingLogSetting>("제작수첩"),
                Setting<HotkeyOpenGatheringLogSetting>("채집수첩"),
                Setting<HotkeyOpenFishingLogSetting>("낚시수첩"))
        );
    }
}
