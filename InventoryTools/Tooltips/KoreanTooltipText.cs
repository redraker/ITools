namespace InventoryTools.Tooltips;

internal static class KoreanTooltipText
{
    public static string Storage(string name) => name switch
    {
        "Bags" => "소지품",
        "Retainer Bags" => "집사 소지품",
        "Saddlebag" or "Saddle Bag" or "Saddle Bags" => "초코보 가방",
        "Premium Saddlebag" or "Premium Saddle Bag" or "Premium Saddle Bags" => "프리미엄 초코보 가방",
        "Armory Chest" or "Armoury Chest" => "장비함",
        "Equipped" => "장착 장비",
        "Armoire" => "애장품 보관함",
        "Glamour Chest" or "Glamour Dresser" => "환상의 옷장",
        "Crystals" => "크리스탈",
        "Currency" => "화폐",
        _ => name,
    };

    public static string Source(string name) => name switch
    {
        "Craft Leve" => "제작 의뢰",
        "Battle Leve" => "용병 의뢰",
        "Company Leve" => "총사령부 의뢰",
        "Craft Recipe" => "제작법",
        "Gil Shop" => "길 상점",
        "Special Shop" => "교환 상점",
        "Collectables Exchange Shop" => "소장품 교환",
        "Fishing" => "낚시",
        "Spearfishing" => "작살낚시",
        "Mining" => "채광",
        "Botany" => "원예",
        "Monster Drop" => "몬스터 전리품",
        "Achievement" => "업적",
        "Custom Delivery" => "단골 거래",
        "Desynthesis" => "아이템 분해",
        "Reduction" => "정제",
        "Occult Crescent - South Horn (Treasure Coffer)" => "초승달 섬 남부 (보물상자)",
        "Occult Crescent - North Horn (Treasure Coffer)" => "초승달 섬 북부 (보물상자)",
        "Occult Crescent - South Horn (Pot)" => "초승달 섬 남부 (항아리)",
        "Occult Crescent - North Horn (Pot)" => "초승달 섬 북부 (항아리)",
        "Occult Crescent - South Horn (Golden Coffer)" => "초승달 섬 남부 (금 보물상자)",
        "Occult Crescent - North Horn (Golden Coffer)" => "초승달 섬 북부 (금 보물상자)",
        "Palace of the Dead" => "망자의 궁전",
        "Heaven on High" => "천궁탑",
        "Eureka Orthos" => "에우레카 오르토스",
        "Pilgrim's Traverse" => "노르브란트 순례길",
        "Bozja" => "보즈야",
        "Coffer" => "상자",
        _ => name,
    };
}
