using CalamityMod;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.ExtraJumps;
using CalamityMod.Items.Armor.Statigel;
using CalamityMod.Items.Armor.Tarragon;
using CalamityMod.Items.Materials;
using DestroyerTest;
using DestroyerTest.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Equips
{

    [AutoloadEquip(EquipType.Head)]
    public class StatigelStrideVisor : ModItem
    {

        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 26;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 7;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<StatigelArmor>() && legs.type == ModContent.ItemType<StatigelGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.FranciumCalamityWeapons.Items.StatigelStrideVisor.SetBonus");

            player.GetJumpState<StatigelJump>().Enable();
            Player.jumpHeight += (int)(StatigelArmor.SetBonusJumpHeightPercentBoost * 15);
            player.jumpSpeedBoost += StatigelArmor.SetBonusJumpSpeedBoost;

            player.GetDamage<ScepterClass>() += 0.2f;
            player.ScepterClass().ThrowSpeedModifier += 0.1f;
            player.GetCritChance<ScepterClass>() += 13;

            if (player.TryGetModPlayer<StatigelScepterPlayer>(out var sc))
            {
                sc.Active = true;
            }
        }

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadowSubtle = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BlightedGel>(8)
                .AddIngredient<PurifiedGel>(8)
                .AddTile(TileID.Solidifier)
                .Register();
        }
    }

    public class StatigelScepterPlayer : ModPlayer
    {
        public bool Active = false;
        public override void ResetEffects()
        {
            Active = false;
        }

        public override void PostUpdateEquips()
        {
            if (Active)
            {
                
            }
        }
    }
}