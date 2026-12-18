using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class MarketBoardLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("marketboard", "장터",
            Paragraph("장터 시세는 Universalis에서 내려받아 저장한 데이터를 사용합니다."),
            Section("시세 조회 월드",
                Paragraph("추가 월드를 선택하면 소속 월드와 현재 월드에 더해 조회합니다."),
                Setting<MarketBoardUseHomeWorldSetting>("소속 월드"),
                Setting<MarketBoardUseActiveWorldSetting>("현재 월드"),
                Setting<MarketBoardExtraWorldsSetting>("추가 월드")),
            Section("가격 정보 다운로드",
            Paragraph("자동 다운로드를 끄면 장터 시세 새로 고침 버튼을 눌러 가격을 내려받을 수 있습니다."),
                Setting<AutomaticallyDownloadPricesSetting>("가격 자동 다운로드"),
                Setting<MarketRefreshTimeHoursSetting>("가격 보관 시간(시간)"),
                Setting<MarketBoardSaleCountLimitSetting>("거래 내역 조회 기간(일)"))
        );
    }
}
