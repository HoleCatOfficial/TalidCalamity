using CalamityMod.Buffs.StatDebuffs;
using Talid.Common;
using Talid.Content.Projectiles.Weapon.Scepter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Talid.Content.Projectiles.ParentClasses;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class CausticShot : ScepterShot
    {
        public override void SetStaticDefaults()
        {
            TrailType = 7;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;

            TrailColor = new Color(140, 234, 87);
            DustColor = new Color(140, 234, 87);
            BounceDust = KillDust;
            KillDust = DustID.FireworksRGB;
            TileBounce = false;
            TileKill = true;
            Homing = true;
            Projectile.Resize(16, 16);
            TrailAmplitude = 20f;
            Debuff = ModContent.BuffType<Irradiated>();
            DebuffTime = 600;
        }
    }
}