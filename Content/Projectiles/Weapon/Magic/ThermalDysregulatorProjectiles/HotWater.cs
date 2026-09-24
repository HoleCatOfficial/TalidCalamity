using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Magic.ThermalDysregulatorProjectiles
{
    public class HotWater : ModProjectile
    {
        public override string Texture => "FranciumCalamityWeapons/Content/Particles/ParticleDrawEntity";
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.4f);
            // Gravity effect
            Projectile.velocity.Y += 0.1f;



            // Spawn dust
            for (int i = 0; i < 3; i++)
            {
                int dustIndex = Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Water,
                    Projectile.velocity.X * 0.2f,
                    Projectile.velocity.Y * 0.2f,
                    100,
                    default,
                    1.2f
                );
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].scale = 0.8f + Main.rand.NextFloat() * 0.4f;
            }
        }
    }
}