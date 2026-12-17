using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalamityMod.NPCs.BrimstoneElemental;
using Microsoft.Xna.Framework;
using OpusLib;
using OpusLib.Content.Helpers;
using rail;
using Talid.Content.Equips.ScepterAccessories;
using Talid.Content.Projectiles.ParentClasses;
using TalidCalamity.Content.Projectiles.player.Accessory;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Equips.ScepterAccessories
{
    public class BrimstoneScroll : LateHardmodeScroll
    {
        public override void SetStaticDefaults()
        {
            OpusNPCDropHelper.DropsFromNPC[Type] = new NPCDropData(ModContent.NPCType<BrimstoneElemental>(), ItemDropRule.Common(Type, 4));
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<ScrollManager>().CurrentThrownEffects.Add(new BrimstoneScrollEffect());
        }
    }

    public class BrimstoneScrollEffect : ThrownScepterEffect
    {
        public override string Name => "BrimstoneScroll";

        public override void HitNPCEffect(Projectile projectile, NPC target, NPC.HitInfo info)
        {
            if (Main.rand.NextBool(3))
            {
                Opus.RadialSpreadProjectile(ModContent.ProjectileType<SulfurSign>(), 3, target.Center, (int)(projectile.damage * 0.2f), 2, 20f, target.whoAmI, offset: Main.rand.NextFloat(MathHelper.TwoPi));
            }
        }
    }
}
