using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Items.Armor.Victide;
using CalamityMod.Items.Materials;
using DestroyerTest.Common;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Equips
{

    [AutoloadEquip(EquipType.Head)]
    public class VictideHeaddress : ModItem
    {

        public override void SetStaticDefaults()
        {
            // If your head equipment should draw hair while drawn, use one of the following:
            // ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false; // Don't draw the head at all. Used by Space Creature Mask
            ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true; // Draw hair as if a hat was covering the top. Used by Wizards Hat
                                                                  //ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true; // Draw all hair as normal. Used by Mime Mask, Sunglasses
                                                                  // ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;

        }

        public override void SetDefaults()
        {
            Item.width = 30; // Width of the item
            Item.height = 26; // Height of the item
            Item.value = Item.sellPrice(gold: 1); // How many coins the item is worth
            Item.rare = ItemRarityID.Green; // The rarity of the item
            Item.defense = 18; // The amount of defense the item will give when equipped
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<VictideBreastplate>() && legs.type == ModContent.ItemType<VictideGreaves>();
        }

        public override void UpdateEquip(Player player)
        {
            player.ScepterClass().Range += 100;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = Language.GetTextValue("Mods.FranciumCalamityWeapons.Items.VictideHeaddress.SetBonus");

            if (player.TryGetModPlayer<VictideHeaddressPlayer>(out var Headdress))
            {
                Headdress.Active = true;
            }
        }

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SeaRemains>(3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }

    public class VictideHeaddressPlayer : ModPlayer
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

    public class VictideHeaddressOwnedProjectiles : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[projectile.owner];
            if (player.TryGetModPlayer<VictideHeaddressPlayer>(out var Headdress))
            {
                if (Headdress.Active && projectile.DamageType.CountsAsClass(ModContent.GetInstance<ScepterClass>()))
                {
                    if (Main.rand.NextBool(4))
                    {
                        target.AddBuff(ModContent.BuffType<Eutrophication>(), 180);
                    }
                }
            }
        }
    }
}