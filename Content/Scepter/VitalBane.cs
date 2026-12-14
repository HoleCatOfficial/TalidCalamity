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
    public class VitalBane : ScepterItem
    {
        public override int Width => 80;
        public override int Height => 80;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 445;
            ShootCrit = 4;
            ThrowCrit = 14;
            KB = 6;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<IncarnadineRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<LifeBolt>();
            ThrowID = ModContent.ProjectileType<VitalBaneThrown>();

            // Optional: change sounds
            ShootSound = new SoundStyle("TalidCalamity/Audio/BrimstoneBigShoot") with { MaxInstances = 0, PitchVariance = 0.5f };
            ThrowSound = new SoundStyle("TalidCalamity/Audio/MagicSwing", 3) with { MaxInstances = 0, PitchVariance = 0.5f };

            // Refresh defaults after overriding values
            base.SetDefaults();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<UelibloomBar>(6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }


}