using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class CraftOverlayLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("craft-overlay", "제작 오버레이",
            Paragraph("게임 화면에서 활성 제작 목록에 남은 항목을 작은 패널로 확인합니다."),
            Section("표시",
                Setting<CraftOverlayMaxExpandedItemsSetting>("펼쳤을 때 표시할 아이템 수"),
                Setting<CraftOverlayHideSetting>("임무 및 연출 중 숨기기")),
            Section("동작",
                Setting<CraftOverlayRememberStateSetting>("다시 불러와도 열린 상태 유지"))
        );
    }
}
