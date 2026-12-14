using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Talid.Content.Scepter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class BrimstoneFlamesShot : ElementalScepterShot
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetStaticDefaults()
        {
            TrailType = 10;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            TrailColor = Color.Red;
            DustColor = default;
            TravelDust = (int)CalamityDusts.Brimstone;
            KillDust = (int)CalamityDusts.Brimstone;
            Projectile.Resize(16, 16);
            TrailAmplitude = 10f;

            Debuff = ModContent.BuffType<BrimstoneFlames>();
            DebuffTime = 300;
            DetectionRad = 1200;
        }
    }
}