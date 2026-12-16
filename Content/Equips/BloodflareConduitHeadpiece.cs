using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Bloodflare;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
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

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && proj.DamageType.CountsAsClass<ScepterClass>() && Main.rand.NextBool(15) && !DTUtils.CantTriggerEquipEffects[proj.type] && proj.ModProjectile is not ThrownScepter)
            {
                //spawns blood orb pickups.
            }
        }
    }
}
