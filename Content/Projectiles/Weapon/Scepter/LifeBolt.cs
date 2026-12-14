using System.Linq;
using BreadLibrary.Core.Graphics.Particles;
using Talid.Common;
using Talid.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class LifeBolt : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 100;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.ArmorPenetration = 120;
            Projectile.penetrate = 5;
        }

        public Color LifeGreen = new Color(159, 202, 172);

        public float trailOffset = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            trailOffset -= 0.04f;


            SpriteBatch spriteBatch = Main.spriteBatch;
            DTUtils Utility = new DTUtils();

            DTTrail.DrawTrail(spriteBatch, DTAssetLib.Streak(14, true).Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 14, LifeGreen, trailOffset);

            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, LifeGreen with { A = 0 }, 0f, TextureAssets.Projectile[Type].Value.Size() / 2f, Opus.Sine(0.5f, 0.25f, 0.8f), SpriteEffects.None);
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 }, 0f, TextureAssets.Projectile[Type].Value.Size() / 2f, Opus.Sine(0.25f, 0.125f, 0.8f), SpriteEffects.None);

            return false;
        }

        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();
            Lighting.AddLight(Projectile.Center, LifeGreen.ToVector3() * 0.2f);

            PointGlowPreMultiplied glow = new();
            glow.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), -Projectile.velocity * 0.2f, LifeGreen, 0.5f);
            ParticleEngine.BehindProjectiles.Add(glow);
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }


    }
}