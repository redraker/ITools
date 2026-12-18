using System.Collections.Generic;
using InventoryTools.Logic.Settings.Abstract;
using InventoryTools.Services;
using Microsoft.Extensions.Logging;

namespace InventoryTools.Logic.Settings;

public class TooltipGlamourReadySetDisplayModeSetting : ChoiceSetting<GlamourReadySetDisplayMode>
{
    public override GlamourReadySetDisplayMode DefaultValue { get; set; } = GlamourReadySetDisplayMode.Compact;

    public override GlamourReadySetDisplayMode CurrentValue(InventoryToolsConfiguration configuration)
    {
        return configuration.TooltipGlamourReadySetDisplayMode;
    }

    public override void UpdateFilterConfiguration(InventoryToolsConfiguration configuration, GlamourReadySetDisplayMode newValue)
    {
        configuration.TooltipGlamourReadySetDisplayMode = newValue;
    }

    public override string Key { get; set; } = "TooltipGlamourReadySetDisplayMode";
    public override string Name { get; set; } = "Display Mode";

    public override string WizardName { get; } = "Display Mode";

    public override string HelpText { get; set; } =
        "자세히 표시하면 각 부위의 보유 상태가 나오고, 간단히 표시하면 수량만 나옵니다.";
    
    public override Dictionary<GlamourReadySetDisplayMode, string> Choices => new()
    {
        { GlamourReadySetDisplayMode.Detailed, "자세히(모든 부위 표시)" },
        { GlamourReadySetDisplayMode.Compact, "간단히(수량 요약)" },
    };

    public override string Version => "1.12.0.0";

    public TooltipGlamourReadySetDisplayModeSetting(ILogger<TooltipGlamourReadySetDisplayModeSetting> logger, ImGuiService imGuiService) : base(logger, imGuiService)
    {
    }
}
