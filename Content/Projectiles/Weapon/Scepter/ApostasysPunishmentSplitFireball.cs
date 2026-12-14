using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using Talid.Common;
using Talid.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class ApostasysPunishmentSplitFireball : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 3;
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.penetrate = 5;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;

            DTTrail.DrawTrail(spriteBatch, DTAssetLib.Streak(9, true).Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 24f, new Color(153, 73, 43), 0f);

            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float fade = (float)(i) / (float)Projectile.oldPos.Length;
                Color trailColor = Color.White;
                float ScaleMult = MathHelper.Lerp(0.25f, 0f, fade);

                Vector2 drawPosition = Projectile.OldCenter()[i] - Main.screenPosition;
                Main.EntitySpriteDraw(DTAssetLib.FeatheredCircle.Value, drawPosition, null, trailColor with { A = 0 }, Projectile.oldRot[i], DTAssetLib.FeatheredCircle.Value.Size() / 2, Projectile.scale * ScaleMult, SpriteEffects.None, 0);
            }

            return false;
        }

        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();


            Fire fire1 = new();
            fire1.PrepareFire(Projectile.Center, Projectile.velocity * 0.1f, DTUtils.RandomDirection(2), Main.rand.NextFloat(0.1f, 0.2f), new Color(255, 191, 73) * 0.5f, 0.5f, 20, FireDrawMode.Additive, PixelLayer.AboveNPCs);
            ParticleEngine.Particles.Add(fire1);

            Fire fire2 = new();
            fire2.PrepareFire(Projectile.Center, Projectile.velocity * 0.1f, DTUtils.RandomDirection(2), Main.rand.NextFloat(0.1f, 0.2f), new Color(206, 116, 59) * 0.5f, 0.7f, 30, FireDrawMode.Additive, PixelLayer.AboveNPCs);
            ParticleEngine.Particles.Add(fire2);




            PixelParticle Fx = new();
            Fx.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 0.1f, new Color(255, 191, 73), 2f, 30);
            ParticleEngine.Particles.Add(Fx);


            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Projectile.velocity.Y += 0.4f;
            if (Projectile.velocity.Y > 24f)
            {
                Projectile.velocity.Y = 24f;
            }
            Projectile.velocity.X *= 0.99f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, Projectile.Center);

            FireRing fire1 = new();
            fire1.Prepare(Projectile.Center, Vector2.Zero, new Color(153, 73, 43), 0.01f, 0.0001f, 0.04f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire1);


            Projectile.velocity = oldVelocity * -0.9f;
            return false;
        }

        public override void OnKill(int timeLeft)
        {

            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, Projectile.Center);

            FireRing fire1 = new();
            fire1.Prepare(Projectile.Center, Vector2.Zero, new Color(153, 73, 43), 0.01f, 0.001f, 0.08f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire1);

            FireRing fire2 = new();
            fire2.Prepare(Projectile.Center, Vector2.Zero, new Color(206, 116, 59), 0.01f, 0.001f, 0.06f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire2);

            FireRing fire3 = new();
            fire3.Prepare(Projectile.Center, Vector2.Zero, new Color(255, 191, 73), 0.01f, 0.001f, 0.04f, BlendState.Additive);
            ParticleEngine.Particles.Add(fire3);

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HolyInferno>(), 300);
        }
    }
}
