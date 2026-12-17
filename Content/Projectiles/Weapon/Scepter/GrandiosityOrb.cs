using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using ReLogic.Utilities;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Particles;
using Talid.Content.Projectiles.Weapon.Magic;
using TalidCalamity.Content.Projectiles.player.Accessory;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class GrandiosityOrb : ModProjectile
    {
        public int State = 0;
        public int Target => (int)Projectile.ai[0];
        public Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 140;
            Projectile.tileCollide = false;
            Projectile.Opacity = 0f;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.frameCounter++ % 4 == 0)
            {
                Projectile.frame++;
                if (Projectile.frame > Main.projFrames[Type] - 1)
                {
                    Projectile.frame = 0;
                }
            }

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.DeepSkyBlue with { A = 0 } * 0.5f) with { scale = new Vector2(1.5f) });

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White with { A = 0 }));
            return false;
        }


        Vector2 Pointing;
        public override void AI()
        {
            Projectile.ai[1]++;

            if (Target > 0)
            {
                Pointing = Projectile.Center.DirectionTo(Main.npc[Target].Center);
            }
            else
            {
                Projectile.Kill();
            }

            Projectile.velocity *= 0.87f;

            if (Projectile.timeLeft < 60)
            {
                Projectile.Opacity -= 0.02f;
            }

            if (Projectile.ai[1] < 20)
            {
                Projectile.Opacity += 0.06f;
            }
            else
            {
                if (Projectile.ai[1] < 80)
                {
                    if (Projectile.ai[1] == 21)
                    {
                        BloomRingSharp ring = new();
                        ring.Prepare(Projectile.Center, Vector2.Zero, Color.DeepSkyBlue, 0.05f, 0.005f, 0.9f, BlendState.Additive);
                        ParticleEngine.Particles.Add(ring);

                        SoundEngine.PlaySound(new SoundStyle("TalidCalamity/Audio/GrandiosityOrbShoot") with { PitchVariance = 0.5f, Volume = 0.7f }, Projectile.Center);

                        int dir = Main.rand.NextBool() ? 1 : -1;
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Pointing * 0.0001f, ModContent.ProjectileType<GrandiosityOrbBeam>(), Projectile.damage, 6, Projectile.owner, Pointing.ToRotation() + (MathHelper.PiOver4 * dir), dir);

                    }
                }
            }
        }
    }

    public class GrandiosityOrbBeam : ModProjectile, IDrawPixelated
    {
        public override string Texture => DTUtils.NoTexture;

        PixelLayer IDrawPixelated.PixelLayer => PixelLayer.AbovePlayer;

        public override void SetStaticDefaults()
        {
            DTUtils.CantTriggerEquipEffects[Type] = true;
        }
        int dir = 0;
        public override void SetDefaults()
        {
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        float WidthScl = 0f;
        Line L;

        int oF = 0;
        float Rot = 0f;
        void IDrawPixelated.DrawPixelated(SpriteBatch spriteBatch)
        {
            oF -= 30;
            L = new Line(Projectile.Center, Projectile.Center + new Vector2(length, 0).RotatedBy(Projectile.rotation));

            Color color = Color.DeepSkyBlue;

            if (WidthScl < 0.0001f || (L == null || L.GetLineLength < 0.001f))
            {
                return;
            }

            var Cap = spriteBatch.Capture();
            spriteBatch.End();

            Cap.TransformMatrix = PixelationSystem.PixelationMatrix;


            spriteBatch.Begin(Cap);

            //DTTrail.DrawTrailNoTaperPixelated(spriteBatch, BlendState.Additive, DTAssetLib.Streak(8, true).Value, L.GetPointsAlongLine(40).ToList(), [L.GetLineRotation], WidthScl * 50, color with { A = 0 }, oF * 0.1f);


            DTUtils.instance.ScrollingTextureSpine(L, DTAssetLib.Streak(3, true), Color.Blue with { A = 0 } * 0.5f, Main.spriteBatch, BlendState.Additive, oF, WidthScl * 2f);
            spriteBatch.End();
            spriteBatch.Begin(Cap);

            DTUtils.instance.ScrollingTextureSpine(L, DTAssetLib.Streak(5, true), color with { A = 0 } * 0.5f, Main.spriteBatch, BlendState.Additive, oF, WidthScl * 1.2f);
            spriteBatch.End();
            spriteBatch.Begin(Cap);

            //Main.EntitySpriteDraw(DTAssetLib.Laser.Value, Projectile.Center - Main.screenPosition, null, color with { A = 0 }, Projectile.rotation, new Vector2(0, DTAssetLib.Laser.Value.Height / 2), new Vector2(1f, WidthScl * 0.75f), SpriteEffects.None);

            DTUtils.instance.ScrollingTextureSpine(L, DTAssetLib.Streak(13, true), Color.White with { A = 0 }, Main.spriteBatch, BlendState.Additive, oF, WidthScl * 0.5f, 1f);
            spriteBatch.End();
            spriteBatch.Begin(Cap);
            //Main.EntitySpriteDraw(DTAssetLib.Laser.Value, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, new Vector2(0, DTAssetLib.Laser.Value.Height / 2), new Vector2(1f, WidthScl * 0.15f), SpriteEffects.None);



            Rot += 0.3f;

            Main.EntitySpriteDraw(DTAssetLib.Star(3).Value, Projectile.Center - Main.screenPosition, null, color with { A = 0 }, Rot, DTAssetLib.Star(3).Value.Size() / 2, WidthScl * 1.4f, SpriteEffects.None);
            Main.EntitySpriteDraw(DTAssetLib.Star(3).Value, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, Rot, DTAssetLib.Star(3).Value.Size() / 2, WidthScl * 1f, SpriteEffects.None);


            Main.EntitySpriteDraw(DTAssetLib.MiscSparkle144.Value, L.End - Main.screenPosition, null, color with { A = 0 }, 0f, DTAssetLib.MiscSparkle144.Value.Size() / 2, new Vector2(1f, WidthScl * 4f), SpriteEffects.None);
            Main.EntitySpriteDraw(DTAssetLib.MiscSparkle144.Value, L.End - Main.screenPosition, null, Color.White with { A = 0 }, 0f, DTAssetLib.MiscSparkle144.Value.Size() / 2, new Vector2(1f, WidthScl * 5f), SpriteEffects.None);

            Main.EntitySpriteDraw(DTAssetLib.MiscSparkle144.Value, L.End - Main.screenPosition, null, color with { A = 0 }, MathHelper.PiOver2, DTAssetLib.MiscSparkle144.Value.Size() / 2, new Vector2(1f, WidthScl * 10f), SpriteEffects.None);
            Main.EntitySpriteDraw(DTAssetLib.MiscSparkle144.Value, L.End - Main.screenPosition, null, Color.White with { A = 0 }, MathHelper.PiOver2, DTAssetLib.MiscSparkle144.Value.Size() / 2, new Vector2(1f, WidthScl * 8f), SpriteEffects.None);

            spriteBatch.ResetToDefault();
        }

        public override bool PreDraw(ref Color lightColor)
        {

            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            dir = Main.rand.NextBool() ? -1 : 1;
            Projectile.rotation = Projectile.ai[0];
        }


        float length = 2000f;

        public override void AI()
        {
            Projectile.ai[0] += ((MathHelper.PiOver2 + MathHelper.PiOver4) / 180f) * -Projectile.ai[1];
            Projectile.rotation = Projectile.ai[0];

            length = PerformBeamHitscan(6);


            Color color = Color.DeepSkyBlue;

            if (!DTOptimizationsConfig.instance.DisableExcessParticles && length < 2000f)
            {
                PointGlowPreMultiplied glow = new PointGlowPreMultiplied();
                glow.Initialize(Projectile.Center + new Vector2(length, 0).RotatedBy(Projectile.rotation), Main.rand.NextVector2Circular(0.1f, 0.1f), color * 0.5f, 2f);
                ParticleEngine.Particles.Add(glow);

                PointGlowPreMultiplied glow2 = new PointGlowPreMultiplied();
                glow2.Initialize(Projectile.Center + new Vector2(length, 0).RotatedBy(Projectile.rotation), Main.rand.NextVector2Circular(1f, 1f), Color.White, 0.7f);
                ParticleEngine.Particles.Add(glow2);

                PointGlowPreMultiplied glow3 = new PointGlowPreMultiplied();
                glow3.Initialize(Projectile.Center + new Vector2(length, 0).RotatedBy(Projectile.rotation), new Vector2(0f, Main.rand.NextFloat(-2f, -1f)), color, 0.5f);
                ParticleEngine.Particles.Add(glow3);

                PixelParticle pixel = new();
                pixel.Initialize(Projectile.Center + new Vector2(length, 0).RotatedBy(Projectile.rotation), Main.rand.NextVector2Circular(1f, 1f), Color.White, 2f);
                ParticleEngine.Particles.Add(pixel);
            }



            if (Projectile.timeLeft > 60)
            {
                if (WidthScl < 0.5f)
                {
                    WidthScl += 0.04f;
                }
            }
            else
            {
                if (WidthScl > 0)
                {
                    WidthScl -= 0.04f;
                }
                else
                {
                    Projectile.timeLeft = 0;
                }
            }
        }

     

        private float PerformBeamHitscan(int NumSamplePoints)
        {
            Vector2 direction = new Vector2(1f, 0f).RotatedBy(Projectile.rotation);

            float[] laserScanResults = new float[NumSamplePoints];

            Collision.LaserScan(
                Projectile.Center,
                direction,
                0f,
                2000f,
                laserScanResults
            );

            float averageLengthSample = 0f;

            for (int i = 0; i < laserScanResults.Length; i++)
            {
                averageLengthSample += laserScanResults[i];
            }

            return averageLengthSample / NumSamplePoints;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {


            Vector2 start = L == null ? Projectile.Center : L.Start;

            Vector2 S = Projectile.velocity;
            Vector2 end = L == null ? Projectile.Center : L.End;

            float collisionPoint = 0f;

            float beamWidth = 30f * WidthScl; // scale this how you want

            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, beamWidth, ref collisionPoint);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite with { MaxInstances = 0 }, target.Center);

            target.AddBuff(ModContent.BuffType<AuricRebuke>(), 240);
            target.immune[Projectile.owner] = 0;
        }


    }
}
