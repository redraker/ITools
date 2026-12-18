using InventoryTools.Logic.Settings;
using InventoryTools.Ui.Config.Layouts;

namespace InventoryTools.Ui.Config.ConfigLayouts;

public class TooltipsLayout : ConfigLayout
{
    public override PageLayout Build()
    {
        return PageGroup("tooltips", "툴팁",
            Page("tooltips/general", "일반",
                Paragraph("게임 아이템 툴팁에 추가 정보를 표시합니다. 아래 옵션을 사용하려면 툴팁 추가 정보를 켜세요."),
                Setting<ShowTooltipsSetting>("툴팁 추가 정보 사용"),
                EnabledBy<ShowTooltipsSetting>(
                    Setting<ImGuiTooltipModeSetting>("Allagan Tools 창에도 표시"),
                    Setting<TooltipDisplayHeaderSetting>("추가한 줄에 플러그인 이름 표시"),
                    Setting<TooltipCategoryWhitelistSetting>("표시할 아이템 분류"),
                    Setting<TooltipCategoryBlacklistSetting>("위 목록에 있는 분류 제외"))),
            Page("tooltips/appearance", "모양",
                Paragraph("툴팁에 추가되는 줄의 기본 모양입니다. 글자 색상은 기능별로 바꿀 수 있습니다."),
                Setting<TooltipColorSetting>("기본 글자 색상"),
                Setting<TooltipHeaderLinesSetting>("위쪽 빈 줄 수"),
                Setting<TooltipFooterLinesSetting>("아래쪽 빈 줄 수")),
            Page("tooltips/locations", "보관 위치",
                Paragraph("이미 보유한 아이템의 위치와 수량을 표시합니다."),
                Setting<TooltipDisplayAmountOwnedSetting>("보유 위치 표시"),
                EnabledBy<TooltipDisplayAmountOwnedSetting>(
                    Setting<TooltipLocationScopeLimitSetting>("검색할 보관 위치"),
                    Setting<TooltipLocationDisplayModeSetting>("표시 방식"),
                    Setting<TooltipAmountOwnedSortSetting>("정렬 순서"),
                    Setting<ToolTipLocationLimitSetting>("최대 표시 개수"),
                    Setting<TooltipCurrentCharacterSetting>("현재 캐릭터만"),
                    Setting<TooltipAddCharacterNameSetting>("캐릭터 이름 함께 표시"),
                    Setting<TooltipAmountOwnedColorSetting>("글자 색상"))),
            Page("tooltips/retrieve", "꺼낼 수량",
                Paragraph("활성 정리 목록이나 제작 목록에 따라 아직 꺼내야 할 수량을 표시합니다."),
                Setting<TooltipDisplayRetrieveAmountSetting>("꺼낼 수량 표시"),
                EnabledBy<TooltipDisplayRetrieveAmountSetting>(
                    Setting<TooltipAmountToRetrieveColorSetting>("글자 색상"))),
            Page("tooltips/market", "장터 시세",
                Paragraph("Universalis에서 가져온 아이템 가격입니다. 평균가와 최저가를 각각 표시할 수 있습니다."),
                Setting<TooltipAverageMarketPriceSetting>("일반·고품질 평균가 표시"),
                Setting<TooltipMinimumMarketPriceSetting>("일반·고품질 최저가 표시"),
                Setting<TooltipMarketPricingColorSetting>("글자 색상")),
            Page("tooltips/unlock", "아이템 해금 상태",
                Paragraph("아이템을 해금한 캐릭터를 확인합니다."),
                Setting<TooltipDisplayUnlockSetting>("해금 상태 표시"),
                EnabledBy<TooltipDisplayUnlockSetting>(
                    Setting<TooltipDisplayUnlockCharacterSetting>("확인할 캐릭터"),
                    Setting<TooltipDisplayUnlockDisplayModeSetting>("표시 방식"),
                    Setting<TooltipDisplayUnlockHideUnlockedSetting>("이미 해금한 캐릭터 숨기기"),
                    Setting<TooltipItemUnlockStatusColorSetting>("글자 색상"))),
            Page("tooltips/coffer", "상자 내용물",
                Paragraph("상자에서 얻을 수 있는 아이템을 표시합니다."),
                Setting<TooltipDisplayCofferLootSetting>("상자 내용물 표시"),
                EnabledBy<TooltipDisplayCofferLootSetting>(
                    Setting<TooltipCofferLootScopeSetting>("검색할 보관 위치"),
                    Setting<TooltipCofferLootColorSetting>("글자 색상"))),
            Page("tooltips/curated", "사용자 지정 목록",
                Paragraph("이 아이템이 들어 있는 사용자 지정 목록을 표시합니다."),
                Setting<TooltipDisplayCuratedListsSetting>("사용자 지정 목록 표시"),
                EnabledBy<TooltipDisplayCuratedListsSetting>(
                    Setting<TooltipCuratedListsSetting>("표시할 목록"),
                    Setting<TooltipCuratedListsMatchQualitySetting>("아이템 품질 일치"),
                    Setting<TooltipCuratedListsColorSetting>("글자 색상"))),
            Page("tooltips/glamour", "의상 투영",
                Paragraph("수집 중인 의상 세트를 이 아이템으로 완성할 수 있는지 표시합니다."),
                Setting<TooltipDisplayGlamourReadySetSetting>("의상 투영 정보 표시"),
                EnabledBy<TooltipDisplayGlamourReadySetSetting>(
                    Setting<TooltipGlamourReadySetScopeSetting>("검색할 보관 위치"),
                    Setting<TooltipGlamourReadySetDisplayModeSetting>("표시 방식"),
                    Setting<TooltipGlamourReadySetColorSetting>("글자 색상"),
                    Setting<TooltipGlamourReadySetAcquiredColorSetting>("획득한 아이템 색상"),
                    Setting<TooltipGlamourReadySetNotAcquiredColorSetting>("미획득 아이템 색상"))),
            Page("tooltips/patch", "재료 추가 패치",
                Paragraph("제작 재료가 추가된 패치를 표시합니다."),
                Setting<TooltipDisplayIngredientPatchSetting>("재료 추가 패치 표시"),
                EnabledBy<TooltipDisplayIngredientPatchSetting>(
                    Setting<TooltipIngredientPatchTooltipColorSetting>("글자 색상"))),
            Page("tooltips/sources", "획득 경로",
                Paragraph("아이템을 얻는 방법을 표시합니다."),
                Setting<TooltipSourceInformationEnabledSetting>("획득 경로 표시"),
                EnabledBy<TooltipSourceInformationEnabledSetting>(
                    Setting<TooltipSourceInformationModifierSetting>("이 키를 누르는 동안 표시"),
                    Setting<TooltipSourceInformationColorSetting>("글자 색상"),
                    Scrollable("sourceInformation", 260,
                        Setting<TooltipSourceInformationSetting>()))),
            Page("tooltips/uses", "사용처",
                Paragraph("아이템을 제작에 사용하거나 교환할 수 있는 곳을 표시합니다."),
                Setting<TooltipUseInformationEnabledSetting>("사용처 표시"),
                EnabledBy<TooltipUseInformationEnabledSetting>(
                    Setting<TooltipUseInformationModifierSetting>("이 키를 누르는 동안 표시"),
                    Setting<TooltipUseInformationColorSetting>("글자 색상"),
                    Scrollable("useInformation", 260,
                        Setting<TooltipUseInformationSetting>())))
        );
    }
}