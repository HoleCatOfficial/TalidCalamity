using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using CalamityMod.Projectiles.Typeless;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class AstralScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.White;
            WidthDim = 34;
            HeightDim = 34;
            DustType = ModContent.DustType<AstralBasic>();
            base.SetDefaults();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 300);
        }

        public override void OnReturn()
        {
            base.OnReturn();


            Vector2 targetPos = Projectile.Center;
            float ceilingLimit = targetPos.Y;
            if (ceilingLimit > Projectile.Center.Y - 200f)
            {
                ceilingLimit = Projectile.Center.Y - 200f;
            }
            for (int i = 0; i < 8; i++)
            {
                Vector2 position2 = Projectile.Center - new Vector2(Main.rand.NextFloat(401) * DTUtils.RandomDirection(2), 600f);
                //position2.Y -= 100 * i;
                Vector2 heading = position2.DirectionTo(targetPos);


                Projectile Star = Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), position2, heading * 30f, ModContent.ProjectileType<AstralStar>(), Projectile.damage / 4, 4f, Projectile.owner, 0f, ceilingLimit);
            }

        }

    }
}

