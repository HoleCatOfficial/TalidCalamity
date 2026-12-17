using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Bloodflare;
using CalamityMod.Items.Materials;
using CalamityMod.Projectiles.Healing;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Talid.Common;
using Talid.Content.Particles;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader; 

namespace TalidCalamity.Content.Equips
{
    [AutoloadEquip(EquipType.Head)]
    public class BloodflareConduitHeadpiece : ModItem
    {
 
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
            Item.defense = 44; // 108
            Item.rare = ModContent.RarityType<PureGreen>();
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) => body.type == ModContent.ItemType<BloodflareBodyArmor>() && legs.type == ModContent.ItemType<BloodflareCuisses>();

        public override void ArmorSetShadows(Player player) => player.armorEffectDrawShadowSubtle = true;

        public override void UpdateArmorSet(Player player)
        {
            var modPlayer = player.Calamity();
            modPlayer.bloodflareSet = true;

            player.GetModPlayer<BloodflareScepterPlayer>().Active = true;
            player.ScepterClass().ThrowSpeedModifier += 0.8f;
            player.DefaultSetBonusText(Item);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ScepterClass>() += 0.15f;
            player.GetAttackSpeed<ScepterClass>() += 0.1f;
        }

        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<Bloodstone>(22).
                AddIngredient<BloodOrb>(11).
                AddIngredient<RuinousSoul>(2).
                AddTile(TileID.MythrilAnvil).
                Register();
        }
    }

    public class BloodflareScepterPlayer : ModPlayer
    {
        public bool Active = false;

        
        public override void ResetEffects()
        {
            Active = false;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && proj.DamageType.CountsAsClass<ScepterClass>() && Main.rand.NextBool(15) && !DTUtils.CantTriggerEquipEffects[proj.type])
            {
                //spawns blood orb pickups.

                SoundStyle hitSound = new("CalamityMod/Sounds/NPCKilled/PerfLargeDeath");
                SoundEngine.PlaySound(hitSound with { Volume = 0.5f }, target.Center);

                SimpleExplosionParticle Explosion = new();
                Explosion.Prepare(target.Center, Vector2.Zero, Color.DarkRed, 0.1f, 0.05f, 1.7f, BlendState.AlphaBlend);
                ParticleEngine.BehindProjectiles.Add(Explosion);
                SimpleExplosionParticle Explosion2 = new();
                Explosion2.Prepare(target.Center, Vector2.Zero, Color.DarkRed * 0.5f, 0.1f, 0.05f, 1f, BlendState.AlphaBlend);
                ParticleEngine.BehindProjectiles.Add(Explosion2);

                Opus.RadialSpreadDustRandom(DustID.Blood, 10, target.Center, 0, default, 1f, 8);
                Opus.RadialSpreadDustRandom(DustID.FireworksRGB, 10, target.Center, 0, Color.DarkRed, 1f, 8);
                Opus.RadialSpreadDustRandom(DustID.Blood, 6, target.Center, 0, default, 0.75f, 6);

                Opus.RadialSpreadProjectile(ModContent.ProjectileType<BloodstoneHealOrb>(), 3, target.Center, 5, 0f, 2f, offset: Main.rand.NextFloat(MathHelper.TwoPi));

            }
        }
    }
}
