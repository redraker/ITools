using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class HistoryLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("history", "기록",
            Paragraph("소지품의 획득, 제거, 이동을 기록합니다. 기록 목록은 이 데이터를 사용합니다."),
            Paragraph("기록 목록을 사용하려면 이 기능을 켜야 합니다."),
            Section("기록",
                Setting<HistoryEnabledSetting>("소지품 변경 기록"),
                EnabledBy<HistoryEnabledSetting>(
                    Setting<HistoryTrackEventsSetting>("기록할 이벤트")))
        );
    }
}
