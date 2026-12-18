using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Services;
using Microsoft.Extensions.Logging;

namespace InventoryTools.Logic.Settings;

public class TooltipDisplayCofferLootSetting : BooleanSetting
{
    public override bool DefaultValue { get; set; } = false;

    public override bool CurrentValue(InventoryToolsConfiguration configuration)
    {
        return configuration.TooltipDisplayCofferLoot;
    }

    public override void UpdateFilterConfiguration(InventoryToolsConfiguration configuration, bool newValue)
    {
        configuration.TooltipDisplayCofferLoot = newValue;
    }

    public override string Key { get; set; } = "TooltipDisplayCofferLoot";
    public override string Name { get; set; } = "Coffer Loot Info";

    public override string WizardName { get; } = "Coffer Loot Info";

    public override string HelpText { get; set; } =
        "상자나 카드 팩에 들어 있을 수 있는 아이템 중 이미 보유한 개수를 표시합니다.";
    
    public override string Version => "1.12.0.0";

    public TooltipDisplayCofferLootSetting(ILogger<TooltipDisplayCofferLootSetting> logger, ImGuiService imGuiService) : base(logger, imGuiService)
    {
    }
}
