using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class GeneralLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("general", "일반",
            Section("저장",
                Paragraph("Allagan Tools가 수집한 소지품 기록을 언제 저장할지 설정합니다."),
                Setting<AutoSaveSetting>("자동 저장"),
                EnabledBy<AutoSaveSetting>(
                    Setting<AutoSaveTimeSetting>("자동 저장 간격(분)")),
                Setting<PersistDataSetting>()),
            Section("연동",
                Paragraph("다른 화면이나 플러그인에서 Allagan Tools에 접근하는 방법을 설정합니다."),
                Setting<AddTitleMenuButtonSetting>("타이틀 화면에 버튼 추가"),
                Setting<CompendiumWotsitSetting>("Wotsit에 도감 창 표시")),
            Section("연동",
                Paragraph("다른 화면이나 플러그인에서 Allagan Tools에 접근하는 방법을 설정합니다."),
                Setting<ActiveCraftListSetting>())
        );
    }
}