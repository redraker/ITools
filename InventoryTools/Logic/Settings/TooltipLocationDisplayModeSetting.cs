using System.Collections.Generic;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Services;
using Microsoft.Extensions.Logging;

namespace InventoryTools.Logic.Settings;

public class TooltipLocationDisplayModeSetting : ChoiceSetting<TooltipLocationDisplayMode>
{
    public override TooltipLocationDisplayMode DefaultValue { get; set; } =
        TooltipLocationDisplayMode.CharacterCategoryQuantityQuality;
    public override TooltipLocationDisplayMode CurrentValue(InventoryToolsConfiguration configuration)
    {
        return configuration.TooltipLocationDisplayMode;
    }

    public override void UpdateFilterConfiguration(InventoryToolsConfiguration configuration, TooltipLocationDisplayMode newValue)
    {
        configuration.TooltipLocationDisplayMode = newValue;
    }

    public override string Key { get; set; } = "TooltipLocationDisplayMode";
    public override string Name { get; set; } = "Add Item Locations (Display Mode)";

    public override string WizardName { get; } = "Display Mode";

    public override string HelpText { get; set; } =
        "보유 위치 표기 형식을 선택합니다. 보유 위치 표시를 켜야 적용됩니다.";
    
    public override Dictionary<TooltipLocationDisplayMode, string> Choices
    {
        get
        {
            return new Dictionary<TooltipLocationDisplayMode, string>()
            {
                { TooltipLocationDisplayMode.CharacterQuantityQuality, "캐릭터·집사 - 수량 - 품질" },
                { TooltipLocationDisplayMode.CharacterBagSlotQuality, "캐릭터·집사 - 가방 - 칸 - 품질" },
                { TooltipLocationDisplayMode.CharacterBagSlotQuantity, "캐릭터·집사 - 가방 - 칸 - 수량" },
                {
                    TooltipLocationDisplayMode.CharacterCategoryQuantityQuality,
                    "Character/Retainer - Category - Quantity - Quality"
                },
                {
                    TooltipLocationDisplayMode.CharacterWorldCategoryQuantityQuality,
                    "Character/Retainer - World - Category - Quantity - Quality"
                },
            };
        }
    }
    public override string Version => "1.7.0.0";

    public TooltipLocationDisplayModeSetting(ILogger<TooltipLocationDisplayModeSetting> logger, ImGuiService imGuiService) : base(logger, imGuiService)
    {
    }
}