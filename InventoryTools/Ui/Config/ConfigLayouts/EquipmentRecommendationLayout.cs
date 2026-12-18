using InventoryTools.EquipmentSuggest;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class EquipmentRecommendationLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("equipment-recommendation", "장비 추천",
            Paragraph("현재 장비를 착용 가능한 장비와 비교하여 교체 후보를 추천합니다. 아래 값은 추천 화면의 기본 설정입니다."),
            Section("기본값",
                Setting<EquipmentSuggestModeSetting>("추천 기준"),
                Setting<EquipmentSuggestViewModeSetting>("레이아웃"))
        );
    }
}
