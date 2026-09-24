using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Buffs.StatDebuffs;
using DestroyerTest.Common;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class CausticBlob : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;

            
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float fade = (float)(i) / (float)Projectile.oldPos.Length;
                Color trailColor = new Color(140, 234, 87) * fade.Inverse() * 0.3f;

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
            Fx.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 0.1f, Color.LimeGreen, 2f, 30);
            ParticleEngine.Particles.Add(Fx);

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
      
            Projectile.velocity.Y += 0.2f;
            if (Projectile.velocity.Y > 24f)
            {
                Projectile.velocity.Y = 24f;
            }
            Projectile.velocity.X *= 0.99f;
        }


        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CausticAoE>(), 30, 0f, Projectile.owner);
            SoundEngine.PlaySound(new SoundStyle("FranciumCalamityWeapons/Audio/CausticImpactLarge") with { PitchVariance = 2f, Volume = 0.6f, MaxInstances = 0 }, Projectile.Center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Irradiated>(), 240);
        }
    }
}