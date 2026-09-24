using CalamityMod;
using DestroyerTest.Rarity.Scepter;
using GlowmaskHelper.Content;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Equips.AbyssalNeptuneSet
{
    [AutoloadGlowmask]
    [AutoloadEquip(EquipType.Legs)]
    public class AbyssalNeptuneCuisses : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<CerisePinkRarity>();
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.Calamity().ironBoots = true;
        }

    }
}