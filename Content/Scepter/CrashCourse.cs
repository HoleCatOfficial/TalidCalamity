using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.FurnitureMonolith;
using CalamityMod.Projectiles.Typeless;
using DestroyerTest.Content.Scepter;
using DestroyerTest.Rarity.Scepter;
using FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Scepter
{
    public class CrashCourse : ScepterItem
    {
        public override int Width => 64;
        public override int Height => 66;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 100;
            ShootCrit = 4;
            ThrowCrit = 14;
            KB = 6;
            AdditiveValue = 1;
            Rarity = ModContent.RarityType<CerisePinkRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<CrashCoursePing>();
            ThrowID = ModContent.ProjectileType<CrashCourseThrown>();

            // Refresh defaults after overriding values
            base.SetDefaults();
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);

            if (player.altFunctionUse != 2)
            {
                position = Main.MouseWorld;
                velocity *= 0.00001f;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AstralScepter>()
                .AddIngredient<CosmicCrisis>()
                .AddIngredient<AstralBar>(10)
                .AddIngredient<LifeAlloy>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
