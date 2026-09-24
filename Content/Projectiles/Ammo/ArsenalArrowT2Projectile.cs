using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using CalamityMod.Buffs.StatDebuffs;
using DestroyerTest.Content.Particles;
using GlowmaskHelper.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Ammo
{
    [AutoloadGlowmask()]
    public class ArsenalArrowT2Projectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FiresFewerFromDaedalusStormbow[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;

            Projectile.arrow = true;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 1200;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, TextureAssets.Projectile[Type].Value.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public Color PhaseSlayerOrange = new Color(255, 64, 31);

        public override void AI()
        {
            Projectile.ai[0] += 1f;
            if (Projectile.ai[0] >= 30f)
            {
                Projectile.ai[0] = 15f;
                Projectile.velocity.Y += 0.1f;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.velocity.Y > 16f)
            {
                Projectile.velocity.Y = 16f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ArmorCrunch>(), 300);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

            Projectile.Resize(100, 100);

            for (int i = 0; i < 5; i++)
            {
                TintableSmoke Smoke = new();
                Smoke.Create(Projectile.Center, Main.rand.NextVector2Circular(4, 4), Color.Black, 0.25f, 1.5f, 60, PixelLayer.AboveTiles, true);
                ParticleEngine.Particles.Add(Smoke);

                Spark spark = new();
                spark.PrepareSpark(Projectile.Center, Main.rand.NextVector2Circular(8, 8), 0f, PhaseSlayerOrange, 0.2f, false, 90, SparkDrawMode.Additive, 3f);
                ParticleEngine.Particles.Add(spark);
            }
        }
    }
}