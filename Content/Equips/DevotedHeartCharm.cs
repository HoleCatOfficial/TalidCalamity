using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalamityMod.NPCs.NormalNPCs;
using Talid.Common;
using Talid.Rarity.Scepter;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Equips
{
    public class DevotedHeartCharm : ModItem
    {
        public override void SetStaticDefaults()
        {
            OpusNPCDropHelper.DropsFromNPC[Type] = new NPCDropData(ModContent.NPCType<ImpiousImmolator>(), ItemDropRule.Common(Type, 20));
        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 44;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ModContent.RarityType<IncarnadineRarity>();
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(ModContent.GetInstance<ScepterClass>()) += 0.65f;
            player.GetCritChance<ScepterClass>() += 12;
        }
    }
}
