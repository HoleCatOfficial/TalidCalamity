using System;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using OpusLib;
using Talid.Common;
using Talid.Content.Scepter;
using Talid.Rarity.Scepter;
using TalidCalamity.Content.Projectiles;
using TalidCalamity.Content.Projectiles.Weapon.Scepter;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Scepter
{
    public class GodSlayerScepter : ScepterItem
    {
     

        SoundStyle Throw = new SoundStyle("TalidCalamity/Audio/VoidScepterThrow") with { Volume = 0.75f, PitchVariance = 0.8f };

        public override int Width => 84;

        public override int Height => 84;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
            Opus.ItemChannel_RightChannel_LeftNot.Add(Type);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            ShootDMG = 200;
            ShootCrit = 4;
            ThrowCrit = 14;
            KB = 6;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<IncarnadineRarity>();
            ShootID = ModContent.ProjectileType<BrimstoneShot>();
            ThrowID = ModContent.ProjectileType<GodSlayerScepterThrown>();

            ShootSound = new SoundStyle("TalidCalamity/Audio/CosmicStarSpawn") with { MaxInstances = 0, PitchVariance = 0.3f, Pitch = 0.5f };
        }

        public override void ShootDefaults()
        {
            base.ShootDefaults();

            Item.channel = false;
            Item.useTime = 10;
            Item.useAnimation = 10;
        }

        public override void ThrowDefaults()
        {
            base.ThrowDefaults();

            Item.channel = true;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);

            velocity = velocity.RotatedByRandom(0.6f) * Main.rand.NextFloat(0.6f, 1f);

            if (player.altFunctionUse != 2)
            {
                type = Main.rand.NextBool() ? ModContent.ProjectileType<CosmicStarBlue>() : ModContent.ProjectileType<CosmicStarPink>();
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<DarkPlasma>(8)
            .AddIngredient<CosmiliteBar>(14)
            .AddTile<CosmicAnvil>()
            .Register();
        }
    }
}