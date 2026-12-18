using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class TroubleshootingLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("troubleshooting", "문제 해결",
            Paragraph("획득 추적에 문제가 있을 때 대기 시간을 조절할 수 있습니다."),
            Section("획득 추적",
                Paragraph("제작, 채집, 전리품 획득을 추적해 제작 목록에 반영합니다. 시간은 초 단위이며 연결이나 기기가 느릴 때 값을 늘리면 누락을 줄일 수 있습니다."),
                Setting<AcquisitionTrackerLoginDelaySetting>("로그인 후 탐색 대기 시간"),
                Setting<AcquisitionTrackerPersistStateSetting>("종료 후 추적 유지 시간"))
        );
    }
}
