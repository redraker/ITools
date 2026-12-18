using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class ItemIconsLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("item-icons", "아이템 아이콘",
            Paragraph("비슷한 획득 경로나 사용처가 여러 개일 때 아이콘을 하나로 묶을 수 있습니다. 아래에서 유형마다 묶음 방식을 지정할 수 있습니다."),
            Section("획득 경로",
                Scrollable("sourceIconGrouping", 320,
                    Setting<SourceIconGroupingSetting>())),
            Section("사용처",
                Scrollable("useIconGrouping", 200,
                    Setting<UseIconGroupingSetting>()))
        );
    }
}