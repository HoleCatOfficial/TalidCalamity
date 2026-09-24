using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using CalamityMod.Buffs.DamageOverTime;

using DestroyerTest.Content.Particles;
using GlowmaskHelper.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Ammo
{
    [AutoloadGlowmask()]
    public class ArsenalArrowT3Projectile : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FiresFewerFromDaedalusStormbow[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;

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
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Laceration>(), 300);
            target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 300);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            SoundEngine.PlaySound(new SoundStyle("FranciumCalamityWeapons/Audio/PyreMineBlast") with { MaxInstances = 1, Volume = 0.35f, PitchVariance = 0.2f }, Projectile.position);

            Projectile.Resize(200, 200);

            LerpingBloomRingSharp Ring = new();
            Ring.Prepare(Projectile.Center, Vector2.Zero, Color.White, PhaseSlayerOrange, 0.1f, 0.01f, 2f);
            ParticleEngine.Particles.Add(Ring);

            for (int i = 0; i < 9; i++)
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