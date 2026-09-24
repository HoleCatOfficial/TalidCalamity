using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Buffs.StatDebuffs;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class CausticAoE : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
            Projectile.hide = true; // Optional: hide if just visual
            Projectile.netImportant = true;
            Projectile.netUpdate = true;
        }

        public bool DidTheThing = false;
        public override void AI()
        {
            if (DidTheThing == false)
            {
                BloomRingSharp Ring = new();
                Ring.Prepare(Projectile.Center, Vector2.Zero, Color.LimeGreen, 0.1f, 0.001f, 0.6f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring);

                BloomRingSharp Ring2 = new();
                Ring2.Prepare(Projectile.Center, Vector2.Zero, Color.Green * 0.5f, 0.1f, 0.01f, 0.3f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring2);

                for (int i = 0; i < 5; i++)
                {
                    PixelParticle Fx = new();
                    Fx.Initialize(Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), Color.LimeGreen, 2f);
                    ParticleEngine.Particles.Add(Fx);
                }
                DidTheThing = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Irradiated>(), 600);
        }
    }
}