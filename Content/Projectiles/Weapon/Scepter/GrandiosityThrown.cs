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
    public class GrandiosityThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.DeepSkyBlue;
            WidthDim = 62;
            HeightDim = 62;
            DustType = DustID.Electric;
            base.SetDefaults();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);


            Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center, Projectile.velocity.SafeNormalize(Vector2.UnitX) * 10f, ModContent.ProjectileType<GrandiosityOrb>(), Projectile.damage, 4, Projectile.owner, target.whoAmI);
        }

        public override void OnReturn()
        {
            base.OnReturn();

        }

    }
}

