using CalamityMod.Items.LoreItems;
using Talid.Rarity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.CalLoreItems
{

    public class NightmareRoseLore : LoreItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.width = 80;
            Item.height = 56;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ModContent.RarityType<CorruptionSpecialRarity>();
            Item.maxStack = 1;
        }

    }


}
