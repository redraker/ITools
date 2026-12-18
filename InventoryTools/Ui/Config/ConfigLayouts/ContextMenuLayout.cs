using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class ContextMenuLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return Page("context-menu", "우클릭 메뉴",
            Paragraph("게임 우클릭 메뉴에 추가할 항목을 개별로 설정할 수 있습니다."),
            Section("목록",
                Setting<ContextMenuAddToCraftListSetting>("제작 목록에 추가"),
                Setting<ContextMenuAddToActiveCraftListSetting>("활성 제작 목록에 추가"),
                Setting<ContextMenuAddToCuratedListSetting>("사용자 지정 목록에 추가"),
                Setting<ContextMenuAddToFavouritesSetting>("즐겨찾기 추가 또는 제거")),
            Section("상세 정보",
                Paragraph("우클릭한 대상의 Allagan Tools 정보 창을 엽니다."),
                Setting<ContextMenuMoreInformationSetting>("아이템"),
                Setting<ContextMenuMoreInformationNpcsSetting>("NPC"),
                Setting<ContextMenuMoreInformationMonstersSetting>("몬스터")),
            Section("게임에서 열기",
                Paragraph("게임의 각종 수첩을 여는 바로가기입니다."),
                Setting<ContextMenuOpenCraftingLogSetting>("제작수첩"),
                Setting<ContextMenuOpenGatheringLogSetting>("채집수첩"),
                Setting<ContextMenuOpenFishingLogSetting>("낚시수첩")),
            Section("검색",
                Paragraph("검색 위치는 우클릭 메뉴와 Allagan Tools 자체 메뉴에 모두 적용됩니다."),
                Paragraph("플러그인에 기록된 모든 캐릭터의 소지품을 검색할 수 있습니다."),
                Setting<ContextMenuItemSearchSetting>("이 아이템 검색"),
                Paragraph("아래에서 검색할 보관 위치를 지정할 수 있습니다."),
                Setting<ContextMenuItemSearchScopeSetting>("검색할 보관 위치")),
            Section("기타",
                Setting<ContextMenuCopyNameSetting>("아이템 이름 복사"))
        );
    }
}
