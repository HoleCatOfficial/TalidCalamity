using System;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Placeables.Ores;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using OpusLib;
using ReLogic.Utilities;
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
    public class Grandiosity : ScepterItem
    {
        SoundStyle Throw = new SoundStyle("TalidCalamity/Audio/VoidScepterThrow") with { Volume = 0.75f, PitchVariance = 0.8f };

        public override int Width => 84;

        public override int Height => 84;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Opus.ItemChannel_LeftChannel_RightNot.Add(Type);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            ShootDMG = 500;
            ShootCrit = 4;
            ThrowCrit = 14;
            KB = 6;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<IncarnadineRarity>();
            ShootID = ModContent.ProjectileType<GrandiosityHoldout>();
            ThrowID = ModContent.ProjectileType<GrandiosityThrown>();

            
        }

        public override void ShootDefaults()
        {
            base.ShootDefaults();

            Item.channel = true;
            Item.shootSpeed = 0;
            Item.UseSound = null;
            Item.noUseGraphic = true;
            Item.noMelee = true;
        }

        public override void ThrowDefaults()
        {
            base.ThrowDefaults();

            Item.channel = false;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[ModContent.ProjectileType<GrandiosityHoldout>()] < 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<AscendantSpiritEssence>(8)
            .AddIngredient<AuricBar>(9)
            .AddTile<CosmicAnvil>()
            .Register();
        }
    }
}