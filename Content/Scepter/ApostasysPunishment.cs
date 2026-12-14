using CalamityMod.Items.Materials;
using Talid.Content.Scepter;
using Talid.Rarity.Scepter;
using TalidCalamity.Content.Projectiles.Weapon.Scepter;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Scepter
{
    public class ApostasysPunishment : ScepterItem
    {
        public override int Width => 52;
        public override int Height => 52;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 60;
            ShootCrit = 4;
            ThrowCrit = 14;
            KB = 6;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<WineRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<ApostasysPunishmentFireball>();
            ThrowID = ModContent.ProjectileType<ApostasysPunishmentThrown>();

            ShootSound = new SoundStyle("CalamityMod/Sounds/Custom/Providence/ProvidenceBurn") { PitchVariance = 0.3f };

            // Refresh defaults after overriding values
            base.SetDefaults();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<UnholyEssence>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }


}