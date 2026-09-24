using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using CalamityMod.Buffs.StatDebuffs;
using DestroyerTest.Common;
using DestroyerTest.Content.Particles;
using DestroyerTest.Content.Projectiles.Weapon.Scepter;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class CrashCourseMeteor : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 60;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 30;
            Projectile.penetrate = 2;
            Projectile.tileCollide = false;
            Projectile.frame = Main.rand.Next(3);
        }

        public override bool PreDraw(ref Color lightColor)
        {

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;


            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float fade = (float)(i) / (float)Projectile.oldPos.Length;
                Color trailColor = Opus.Sine(new Color(237, 93, 83), new Color(64, 185, 193)) * fade.Inverse() * 0.3f;

                Vector2 drawPosition = Projectile.OldCenter()[i] - Main.screenPosition;
                Main.EntitySpriteDraw(DTAssetLib.PointGlowPreMultiplied.Value, drawPosition, null, trailColor with { A = 0 }, Projectile.oldRot[i], DTAssetLib.PointGlowPreMultiplied.Value.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White));

            return false;
        }

        // Custom AI
        public override void AI()
        {
            SoundStyle[] Options = new SoundStyle[]
            {
                SoundID.LiquidsWaterLava with { Volume = Main.rand.NextFloat(0.01f, 0.2f), PitchVariance = 2f },
                SoundID.LiquidsHoneyLava with { Volume = Main.rand.NextFloat(0.01f, 0.2f), PitchVariance = 2f },
            };
            if (Main.rand.NextBool(3))
            {
                SoundEngine.PlaySound(Main.rand.Next(Options), Projectile.Center);
            }

            PixelParticle Fx = new();
            Fx.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 0.05f, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 2f, 30);
            ParticleEngine.Particles.Add(Fx);

            for (int i = 0; i < 2; i++)
            {
                Fire fire = new();
                fire.PrepareFire(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 0.01f, DTUtils.RandomDirection(2), OpusColorUtils.Darken(Main.rand.NextBool() ? new Color(237, 93, 83): new Color(64, 185, 193), 0.5f), 1f, 40, FireDrawMode.Additive, PixelLayer.AboveTiles);
                ParticleEngine.Particles.Add(fire);
            }

            Projectile.rotation += 0.1f * Projectile.velocity.X;
        }


        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CrashCourseExplosion>(), Projectile.damage, 0f, Projectile.owner);

            SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion, Projectile.Center);
            SoundEngine.PlaySound(DTAssetLib.Impacts.LightMetalHit with { PitchVariance = 0.1f, Volume = 0.1f }, Projectile.Center);
            SoundEngine.PlaySound(DTAssetLib.Impacts.EnergyBounce with { Pitch = -0.5f, PitchVariance = 0.1f }, Projectile.Center);

            FireRing fire1 = new();
            fire1.Prepare(Projectile.Center, Vector2.Zero, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.01f, 0.0001f, 0.1f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire1);

            FireRing fire2 = new();
            fire2.Prepare(Projectile.Center, Vector2.Zero, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.01f, 0.0001f, 0.06f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire2);

            FireRing fire3 = new();
            fire3.Prepare(Projectile.Center, Vector2.Zero, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.01f, 0.0001f, 0.03f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire3);

            for (int i = 0; i < 9; i++)
            {
                HeatseekerSilohSpark spark = new();
                spark.PrepareSpark(Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f), 0f, Main.rand.NextBool() ? new Color(237, 93, 83) : new Color(64, 185, 193), 0.5f, false, 30, SparkDrawMode.Additive, 3f);
                ParticleEngine.Particles.Add(spark);
            }

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Irradiated>(), 240);
        }
    }
}