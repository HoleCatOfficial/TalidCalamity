using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using DestroyerTest.Common;
using DestroyerTest.Content.Projectiles.Weapon.Scepter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class BrimstoneShot : ScepterShot
    {
        public override void SetStaticDefaults()
        {
            TrailType = 9;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;

            TrailColor = Color.Red;
            DustColor = default;
            BounceDust = (int)CalamityDusts.Brimstone;
            KillDust = (int)CalamityDusts.Brimstone;
            TileBounce = false;
            TileKill = true;
            Homing = true;
            Projectile.Resize(16, 16);
            TrailAmplitude = 16f;
            Debuff = ModContent.BuffType<BrimstoneFlames>();
            DebuffTime = 600;
        }
    }
}