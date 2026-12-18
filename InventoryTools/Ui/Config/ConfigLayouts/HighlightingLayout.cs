using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HighlightingLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("highlighting", "강조 표시",
            Paragraph("목록 조건에 맞는 소지품과 가방 탭에 색을 표시합니다. 대부분의 기본값은 목록마다 바꿀 수 있습니다."),
            Section("활성 목록",
                Paragraph("각 창의 강조 표시 버튼, 채팅 명령어 또는 이 페이지에서 강조 표시를 켜고 끌 수 있습니다."),
                Setting<WindowFilterSetting>(),
                Setting<BackgroundFilterSetting>(),
                Setting<SaveBackgroundFilterSetting>("다음 접속에도 선택 유지")
            ),
            Section("강조 표시 조건",
                Setting<HighlightWhenSetting>(),
                Setting<InvertHighlightingSetting>(),
                Setting<InvertTabHighlightingSetting>()),
            Section("색상",
                Setting<HighlightColourSetting>("일치하는 아이템 색상"),
                Setting<TabHighlightColourSetting>("일치하는 탭 색상")),
            Section("이동 대상",
                Paragraph("정리 목록이 지정한 이동 대상 가방과 출발 가방을 동시에 강조할 수 있습니다."),
                Setting<HighlightDestinationSetting>(),
                EnabledBy<HighlightDestinationSetting>(
                    Setting<HighlightDestinationEmptySetting>(),
                    Setting<InvertDestinationHighlightingSetting>(),
                    Setting<HighlightDestinationColourSetting>("이동 대상 색상"))),
            Section("집사 목록",
                Paragraph("호출 초인종 목록에서 조건에 맞는 아이템을 가진 집사를 표시합니다."),
                Setting<ColourRetainerListSetting>("집사 이름에 색상 적용"),
                EnabledBy<ColourRetainerListSetting>(
                    Setting<RetainerListColourSetting>("이름 색상")),
                Setting<ShowItemNumberRetainerListSetting>("아이템 수량 표시")),
            Section("상점 강조 표시",
                Paragraph("상점 창에서 목록과 일치하는 상품을 강조하고 이를 판매하는 NPC를 표시할 수 있습니다."),
                Setting<ShopHighlightingDisableItemsSetting>("조건에 맞지 않는 아이템 흐리게 표시"),
                Setting<ShopHighlightingNpcSetting>("게임 화면에서 상점 NPC 강조"),
                EnabledBy<ShopHighlightingNpcSetting>(
                    Setting<ShopHighlightingNpcColorSetting>("강조 색상"),
                    Setting<ShopHighlightingNpcNameplateIconSetting>("이름표에 아이콘 표시")))
        );
    }
}