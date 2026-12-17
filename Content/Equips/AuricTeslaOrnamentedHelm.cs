using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer.Dashes;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Auric;
using CalamityMod.Items.Armor.Bloodflare;
using CalamityMod.Items.Armor.GodSlayer;
using CalamityMod.Items.Armor.Tarragon;
using CalamityMod.Items.Materials;
using CalamityMod.Projectiles.Healing;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using OpusLib;
using Talid.Common;
using TalidCalamity.Content.Buffs;
using TalidCalamity.Content.Projectiles.Weapon.Scepter;
using TalidCalamity.Content.Scepter;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Equips
{
    [AutoloadEquip(EquipType.Head)]
    public class AuricTeslaOrnamentedHelm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
            Item.defense = 54;
            Item.rare = ModContent.RarityType<BurnishedAuric>();
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) => body.type == ModContent.ItemType<AuricTeslaBodyArmor>() && legs.type == ModContent.ItemType<AuricTeslaCuisses>();

        public override void ArmorSetShadows(Player player) => player.armorEffectDrawOutlines = true;

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = this.GetLocalizedValue("SetBonus");
            var modPlayer = player.Calamity();
            modPlayer.tarraSet = true;
            modPlayer.bloodflareSet = true;
            modPlayer.silvaSet = true;
            modPlayer.auricSet = true;

            player.GetModPlayer<TarragonManePlayer>().Active = true;
            player.AddBuff(ModContent.BuffType<SilvaAttendantBuff>(), 600);
            player.GetModPlayer<SilvaCrownPlayer>().Active = true;
            player.GetModPlayer<BloodflareScepterPlayer>().Active = true;
            player.GetAttackSpeed<ScepterClass>() += 0.22f;
            player.GetModPlayer<AuricScepterPlayer>().Active = true;
            player.ScepterClass().ThrowSpeedModifier += 1.1f;
        }

        public override void UpdateEquip(Player player)
        {

            player.GetDamage<ScepterClass>() += 0.2f;
            player.GetArmorPenetration<ScepterClass>() += 50;
        }

        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<SilvaCrown>().
                AddIngredient<BloodflareConduitHeadpiece>().
                AddIngredient<TarragonMane>().
                AddIngredient<AuricBar>(10).
                AddTile<CosmicAnvil>().
                Register();
        }
    }

    public class AuricScepterPlayer : ModPlayer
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
                target.AddBuff(ModContent.BuffType<AuricRebuke>(), 60 * 14);

                if (hit.Crit && Player.HeldItem.type != ModContent.ItemType<Grandiosity>())
                {

                    Opus.RadialSpreadProjectile(ModContent.ProjectileType<GrandiosityOrb>(), 3, target.Center, proj.damage, 0f, 10f, target.whoAmI, offset: Main.rand.NextFloat(MathHelper.TwoPi));

                }
            }
        }
    }
}
