using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Talid.Common;
using Talid.Common.NPC_Folder;
using Talid.Content.Buffs;
using Talid.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class GrandTrident : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 2;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }

        Vector2 StoredVelocity;
        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();
            if (StuckInNPC)
            {
                if (stuck == null || !stuck.active || stuck.life < 1)
                {
                    Projectile.velocity = StoredVelocity;
                    StuckInNPC = false;
                }

                WasStuckInNPC = true;
                Projectile.velocity *= Vector2.Zero;
                Projectile.Center = stuck.Center + stuckOffset;
                Projectile.gfxOffY = stuck.gfxOffY;


                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, StoredVelocity.RotatedByRandom(0.2f) * Main.rand.NextFloat(-0.5f, -0.2f), 0, Scale: 0.5f);
                dust.noGravity = true;
            }
            else
            {
                if (!StuckInTile)
                {
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                }
                else
                {
                    Projectile.velocity *= Vector2.Zero;

                    Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2().RotatedByRandom(0.2f) * 30f * Main.rand.NextFloat(-0.5f, -0.2f), 0, Scale: 0.5f);
                    dust.noGravity = true;
                }
            }
        }

        float r = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            r += 0.02f;
            if (!StuckInNPC && !StuckInTile)
            {
                DTTrail.DrawTrail(Main.spriteBatch, DTAssetLib.Streak(5, true).Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 40f, Color.DeepSkyBlue, r);
            }

            Opus.DrawGlowOnProj(Projectile, Color.DeepSkyBlue with { A = 0 }, false, 0f);
            Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, Projectile.rotation, TextureAssets.Projectile[Projectile.type].Value.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int length = 98;
            float collisionpoint = 0f;
            Vector2 start = Projectile.Center + new Vector2(length * -0.5f, 0).RotatedBy(Projectile.rotation);
            Vector2 end = Projectile.Center + new Vector2(length * 0.5f, 0).RotatedBy(Projectile.rotation);
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 24, ref collisionpoint);
        }

        bool StuckInNPC = false;
        bool WasStuckInNPC = false;
        NPC stuck = null;
        Vector2 stuckOffset;


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<AuricRebuke>(), 300);

            if (!StuckInTile)
            {
                if (!StuckInNPC)
                {
                    stuck = target;

                    ShockNearby();

                    for (int i = 0; i < Projectile.oldPos.Length; i++)
                    {
                        Dust dust = Dust.NewDustPerfect(Projectile.OldCenter()[i], DustID.Electric, (Projectile.oldRot[i]).ToRotationVector2().RotatedByRandom(0.2f) * 30f * Main.rand.NextFloat(-0.5f, -0.2f), 0, Scale: 0.7f);
                        dust.noGravity = true;

                        Dust dust2 = Dust.NewDustPerfect(Projectile.OldCenter()[i], DustID.Electric, (Projectile.oldRot[i]).ToRotationVector2().RotatedByRandom(0.3f) * 30f * Main.rand.NextFloat(-0.5f, -0.2f), 100, Scale: 1.1f);
                        dust2.noGravity = true;
                    }

                    Projectile.timeLeft = 300;
                    StoredVelocity = Projectile.oldVelocity;
                    stuckOffset = Projectile.Center - target.Center;
                    Projectile.netUpdate = true;
                    //SoundEngine.PlaySound(MoonlordWarnings.LaserFire with { PitchVariance = 0.3f, MaxInstances = 0, Volume = 0.5f }, Projectile.Center);
                    SoundEngine.PlaySound(DTAssetLib.Impacts.HeavyCrit with { PitchVariance = 0.3f, MaxInstances = 0 }, Projectile.Center);
                    StuckInNPC = true;
                }
            }
        }

        bool StuckInTile = false;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!StuckInTile)
            {
                Projectile.timeLeft = 180;
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.OldCenter()[i], DustID.Electric, (Projectile.oldRot[i]).ToRotationVector2().RotatedByRandom(0.2f) * 30f * Main.rand.NextFloat(-0.5f, -0.2f), 0, Scale: 0.7f);
                    dust.noGravity = true;

                    Dust dust2 = Dust.NewDustPerfect(Projectile.OldCenter()[i], DustID.Electric, (Projectile.oldRot[i]).ToRotationVector2().RotatedByRandom(0.3f) * 30f * Main.rand.NextFloat(-0.5f, -0.2f), 100, Scale: 1.1f);
                    dust2.noGravity = true;
                }

                ShockNearby();

                //SoundEngine.PlaySound(MoonlordWarnings.LaserFire with { PitchVariance = 0.3f, MaxInstances = 0, Volume = 0.5f }, Projectile.Center);
                SoundEngine.PlaySound(DTAssetLib.Impacts.HeavyCrit with { PitchVariance = 0.3f, MaxInstances = 0 }, Projectile.Center);
                StuckInTile = true;
            }
            return false;
        }

        void ShockNearby()
        {
            foreach (NPC target in Main.ActiveNPCs)
            {
                if (target.Center.Distance(Projectile.Center) < 400f && !target.friendly)
                {
                    SoundEngine.PlaySound(SoundID.DD2_LightningBugZap, target.Center);

                    Vector2 outer = target.Center;
                    var curve = DTUtils.EasyBezier(Projectile.Center, Projectile.Center.DirectionTo(outer).RotatedByRandom(3f), outer, outer.DirectionFrom(Projectile.Center).RotatedByRandom(3f), 0.5f);
                    var points = curve.GetEvenlySpacedPoints(15);
                    for (int i = 0; i < points.Count; i++)
                    {
                        if (i >= 1)
                        {
                            for (int j = 0; j < 6; j++)
                            {
                                Dust dust = Dust.NewDustPerfect(points[i], DustID.Electric, (points[i].DirectionFrom(points[i - 1]) * 4f).RotatedByRandom(0.2f) * Main.rand.NextFloat(1f, 2f), 0, Scale: 0.2f);
                                dust.noGravity = true;

                                Dust dust2 = Dust.NewDustPerfect(points[i], DustID.Electric, (points[i].DirectionFrom(points[i - 1]) * 4f).RotatedByRandom(0.2f) * Main.rand.NextFloat(1f, 2f), 100, Scale: 0.6f);
                                dust2.noGravity = true;
                            }
                        }


                        PointGlowPreMultiplied ArcGlow = new();
                        ArcGlow.Initialize(Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), Color.DeepSkyBlue with { A = 0 } * 0.05f, 2.5f);
                        ParticleEngine.BehindProjectiles.Add(ArcGlow);

                        PixelParticle Arc = new();
                        Arc.Initialize(points[i], Vector2.Zero, Color.DeepSkyBlue with { A = 0 }, 2f, 60);
                        ParticleEngine.BehindProjectiles.Add(Arc);


                    }

                    target.AddBuff(ModContent.BuffType<AuricRebuke>(), 300);
                    target.SimpleStrikeNPC(Projectile.damage, Math.Sign((target.Center - Projectile.Center).X), false, 1f, DamageClass.Default);

                    if (!target.boss)
                    {
                        target.velocity *= 0.1f;
                    }
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/VoltaicFenzimImpact") with { PitchVariance = 0.3f, Volume = 0.5f }, Projectile.Center);

            if (!StuckInTile && !StuckInNPC)
            {

                for (int i = 0; i < 8; i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, Projectile.oldVelocity.X * 4f, Projectile.oldVelocity.Y * 4f, 0, default, 1.2f);
                }
            }
            else
            {
                for (int i = 0; i < 16; i++)
                {
                    Vector2 velocity = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2().RotatedByRandom(0.15f) * Main.rand.Next(-10, 11);
                    Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, velocity, 0, default, 1.2f);
                }

                for (int i = 0; i < 9; i++)
                {
                    Vector2 velocity = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2().RotatedByRandom(0.15f) * Main.rand.Next(-10, 11);
                    Spark spark = new();
                    spark.PrepareSpark(Projectile.Center, velocity, velocity.ToRotation(), Color.DeepSkyBlue, 0.5f, false, 15, SparkDrawMode.Additive, 2f);
                    ParticleEngine.BehindProjectiles.Add(spark);
                }
            }
        }
    }
}
