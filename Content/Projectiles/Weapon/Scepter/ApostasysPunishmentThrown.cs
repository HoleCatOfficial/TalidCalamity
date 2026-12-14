using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using CalamityMod.Projectiles.Typeless;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using OpusLib;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class ApostasysPunishmentThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = new Color(206, 116, 59);
            WidthDim = 34;
            HeightDim = 34;
            DustType = ModContent.DustType<HolyFireDust>();
            base.SetDefaults();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(ModContent.BuffType<HolyInferno>(), 300);
        }

        public override void OnReturn()
        {
            base.OnReturn();

            Opus.RadialSpreadProjectile(ModContent.ProjectileType<ApostasysPunishmentFireball>(), 5, Projectile.Center, Projectile.damage / 4, 3, offset: Main.rand.NextFloat(MathHelper.TwoPi));
        }

    }
}

