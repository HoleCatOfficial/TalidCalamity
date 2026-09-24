using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using DestroyerTest.Common;
using DestroyerTest.Content.Buffs;
using DestroyerTest.Content.Particles;
using DestroyerTest.Content.Projectiles.Weapon.Scepter;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class CrashCourseExplosion : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetDefaults()
        {
            Projectile.width = 260;
            Projectile.height = 260;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
        }

        public bool DidTheThing = false;
        public override void AI()
        {
            if (DidTheThing == false)
            {
                Opus.RadialSpreadProjectileRandom(ModContent.ProjectileType<MoltenStar>(), 3, Projectile.Center, Projectile.damage / 4, 2, 20f);

                for (int i = 0; i < 12; i++)
                {
                    Spark spark = new();
                    spark.PrepareSpark(Projectile.Center, Main.rand.NextVector2Circular(16f, 16f), 0f, Color.OrangeRed, 1f, true, 240, SparkDrawMode.Additive, 2f);
                    ParticleEngine.Particles.Add(spark);
                }

                BloomRingSharp Ring = new();
                Ring.Prepare(Projectile.Center, Vector2.Zero, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.1f, 0.001f, 1f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring);

                BloomRingSharp Ring2 = new();
                Ring2.Prepare(Projectile.Center, Vector2.Zero, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.1f, 0.01f, 0.6f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring2);

                for (int i = 0; i < 15; i++)
                {
                    PixelParticle Fx = new();
                    Fx.Initialize(Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 2f);
                    ParticleEngine.Particles.Add(Fx);
                }

                
                DidTheThing = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 600);
            target.AddBuff(ModContent.BuffType<DescendantInferno>(), 600);
        }
    }
}