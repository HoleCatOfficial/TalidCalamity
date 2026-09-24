using DestroyerTest.Rarity.Scepter;
using GlowmaskHelper.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Equips.AbyssalNeptuneSet
{
    [AutoloadGlowmask]
    [AutoloadEquip(EquipType.Body)]
    public class AbyssalNeptuneBodyArmor : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<CerisePinkRarity>();
            Item.defense = 17;
        }

        public override void UpdateEquip(Player player)
        {
            Lighting.AddLight(player.Center, new Color(29, 230, 255).ToVector3() * 0.5f);
        }
    }
}