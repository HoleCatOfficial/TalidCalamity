using System;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.ScreenShake;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using ReLogic.Utilities;
using Talid.Common;
using TalidCalamity.Content.Scepter;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class GrandiosityHoldout : ModProjectile
    {
        public override void SetStaticDefaults()
        {

        }
        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 62;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 16000;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        void DrawTrident()
        {

            Texture2D texture = TextureAssets.Projectile[ModContent.ProjectileType<GrandTrident>()].Value;
            float Alpha = MathHelper.Lerp(0f, 0.2f, Normalized);
            float Scale = MathHelper.Lerp(0f, 1f, Normalized);

            Main.spriteBatch.Draw(texture, ShootPos - Main.screenPosition, null, Color.White with { A = 0 } * Alpha, Projectile.rotation + MathHelper.PiOver4, texture.Size() / 2, Projectile.scale * Scale, SpriteEffects.None, 0f);
        }
        float r = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            r += MathHelper.Lerp(0.001f, 0.05f, Normalized);
            SpriteEffects effects = SpriteEffects.None;
            Player player = Main.player[Projectile.owner];

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);

            DrawTrident();

            for (int i = 0; i < 4; i++)
            {
                Main.spriteBatch.Draw(texture, (Projectile.Center + new Vector2(MathHelper.Lerp(0f, 2f, Normalized), 0f).RotatedBy((MathHelper.PiOver2 * i) + r)) - Main.screenPosition, null, Color.White with { A = 0 } * 0.5f, Projectile.rotation, origin, Projectile.scale, effects, 0f);
            }

            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, origin, Projectile.scale, effects, 0f);

            return false;
        }



        Player Owner => Main.player[Projectile.owner];

        public SlotId LoopSlot;
        public SoundStyle Loop = DTAssetLib.LoopedSounds.Electric1 with
        {
            MaxInstances = 0,
            IsLooped = true,
            PauseBehavior = PauseBehavior.PauseWithGame
        };


        public int Charge = 0;

        public int MaxCharge = 100;

        public float Normalized => (float)Charge / (float)MaxCharge;
        public bool MarkFullCharge = false;

        Vector2 ShootPos;
        public override void AI()
        {
            ShootPos = Projectile.Center - new Vector2(Projectile.Size.Length() / 2).RotatedBy(Projectile.rotation + MathHelper.PiOver2);

            if (Owner.HeldItem.type == ModContent.ItemType<Grandiosity>() && Owner.controlUseItem)
            {
                SetPosition();

                if (!SoundEngine.TryGetActiveSound(LoopSlot, out var activeSound))
                {
                    var tracker = new ProjectileAudioTracker(Projectile);
                    LoopSlot = SoundEngine.PlaySound(Loop, Projectile.position, soundInstance =>
                    {
                        soundInstance.Position = Projectile.Center;
                        soundInstance.Pitch = MathHelper.Lerp(-0.7f, 1.8f, Normalized);
                        soundInstance.Volume = MathHelper.Lerp(0f, 0.5f, Normalized);
                        return tracker.IsActiveAndInGame();
                    });
                }
                else
                {
                    activeSound.Volume = MathHelper.Lerp(0f, 0.5f, Normalized);
                    activeSound.Position = Projectile.Center;
                    activeSound.Pitch = MathHelper.Lerp(-0.4f, 0f, Normalized);
                }


                Vector2 Outer = ShootPos + Main.rand.NextVector2Circular(100f, 100f);
                Dust dust = Dust.NewDustPerfect(Outer, DustID.Electric, Outer.DirectionTo(ShootPos) * 5, 0, Scale: 0.7f);
                dust.noGravity = true;

                Vector2 Outer2 = ShootPos + Main.rand.NextVector2Circular(100f, 100f);
                Dust dust2 = Dust.NewDustPerfect(Outer2, DustID.Electric, Outer2.DirectionTo(ShootPos) * 5, 100, Scale: 1.1f);
                dust2.noGravity = true;

                if (DTConfig.instance.ScreenshakeEffects)
                {
                    ScreenShakeSystem.ShakeAt(Projectile.Center, MathHelper.Lerp(0.1f, 1f, Normalized), 10, frequency: 0.5f);
                }

                if (Charge < MaxCharge)
                {
                    Charge++;
                }

                if (Charge >= MaxCharge)
                {
                    if (!MarkFullCharge)
                    {
                        BloomRingSharp ring = new();
                        ring.Prepare(ShootPos, Vector2.Zero, Color.DeepSkyBlue, 0.05f, 0.005f, 0.3f, BlendState.Additive);
                        ParticleEngine.Particles.Add(ring);

                        SoundEngine.PlaySound(DTAssetLib.Impacts.EnergyBounce, Projectile.Center);
                        MarkFullCharge = true;
                    }
                }

            }
            else
            {
                if (Charge > 0)
                {
                    int Damage = (int)MathHelper.Lerp(Projectile.damage * 0.4f, Projectile.damage * 2, Normalized);
                    float VelocityMultiplier = MathHelper.Lerp(1f, 1.5f, Normalized);

                    if (Charge >= MaxCharge && DTConfig.instance.ScreenshakeEffects)
                    {
                        ScreenShakeSystem.ShakeAt(ShootPos, 20f, 90, frequency: 0.5f);


                        BloomRingSharp ring = new();
                        ring.Prepare(ShootPos, Vector2.Zero, Color.DeepSkyBlue, 0.05f, 0.005f, 0.9f, BlendState.Additive);
                        ParticleEngine.Particles.Add(ring);

                        if (!DTConfig.instance.PhotosensitivityMode)
                        {
                            Lighting.AddLight(ShootPos, Color.DeepSkyBlue.ToVector3() * 2f);
                            SunlightModification.Pulse(0.9f, Color.White, 1f);
                        }
                    }

                    SoundEngine.PlaySound(SoundID.DeerclopsIceAttack with { PitchVariance = 0.3f, MaxInstances = 0, Volume = 2 }, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Thunder with { PitchVariance = 0.3f, MaxInstances = 0, Variants = new ReadOnlySpan<int>([0]) }, Projectile.Center);

                    for (int i = 0; i < 12; i++)
                    {
                        Dust dust = Dust.NewDustPerfect(ShootPos, DustID.Electric, (Projectile.Center.DirectionTo(Main.MouseWorld) * 17f).RotatedByRandom(0.2f) * Main.rand.NextFloat(1f, 2f), 0, Scale: 0.7f);
                        dust.noGravity = true;

                        Dust dust2 = Dust.NewDustPerfect(ShootPos, DustID.Electric, (Projectile.Center.DirectionTo(Main.MouseWorld) * 17f).RotatedByRandom(0.2f) * Main.rand.NextFloat(1f, 2f), 100, Scale: 1.1f);
                        dust2.noGravity = true;
                    }
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), ShootPos, Projectile.Center.DirectionTo(Main.MouseWorld) * 17f * VelocityMultiplier, ModContent.ProjectileType<GrandTrident>(), Damage, 5, Projectile.owner);


                    

                    if (DTConfig.instance.WeaponKickback)
                    {
                        Owner.velocity += Projectile.Center.DirectionTo(Main.MouseWorld) * -7f * VelocityMultiplier;
                    }
                }

                Projectile.Kill();
            }
        }

        public void SetPosition()
        {
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - (MathHelper.PiOver4 * 3));

            Projectile.Center = Owner.MountedCenter + new Vector2(50, 0).RotatedBy(Owner.MountedCenter.AngleTo(Main.MouseWorld));
            Projectile.rotation = Owner.MountedCenter.AngleTo(Main.MouseWorld) + MathHelper.PiOver4;
            Projectile.direction = Projectile.spriteDirection = Owner.direction;
            Owner.heldProj = Projectile.whoAmI;
        }
        

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

    }
}