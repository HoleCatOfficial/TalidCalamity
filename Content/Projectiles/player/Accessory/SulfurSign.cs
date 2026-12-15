using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Talid.Common;
using TalidCalamity.Content.Projectiles.Weapon.Scepter;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.player.Accessory
{
    public class SulfurSign : ModProjectile
    {
        public int State = 0;
        public int Target => (int)Projectile.ai[0];
        public Player Owner => Main.player[Projectile.owner];

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.scale = 2;
            Projectile.Opacity = 0f;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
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
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<BrimstoneScrollShotExplosion>(), Projectile.damage / 2, 4, Projectile.owner);
                Projectile.Kill();
            }

            Projectile.velocity *= 0.94f;

            if (Projectile.timeLeft < 60)
            {
                Projectile.Opacity -= 0.02f;
            }

            if (Projectile.ai[1] < 60)
            {
                Projectile.Opacity += 0.02f;
            }
            else
            {
                if (Projectile.ai[1] < 120)
                {
                    if (Projectile.ai[1] == 61)
                    {
                        BloomRingSharp ring = new();
                        ring.Prepare(Projectile.Center, Vector2.Zero, Color.Red, 0.05f, 0.005f, 0.5f, BlendState.Additive);
                        ParticleEngine.Particles.Add(ring);
                    }
                    if (Projectile.ai[1] % 6 == 0)
                    {
                        SoundEngine.PlaySound(new SoundStyle("TalidCalamity/Audio/MagmaLaserShoot") with { PitchVariance = 0.5f }, Projectile.Center);

                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Pointing.RotatedByRandom(1f) * 14f, ModContent.ProjectileType<BrimstoneScrollShot>(), Projectile.damage, 6, Projectile.owner);

                        BloomRingSharp ring = new();
                        ring.Prepare(Projectile.Center, Vector2.Zero, Color.Red, 0.05f, 0.001f, 0.2f, BlendState.Additive);
                        ParticleEngine.Particles.Add(ring);
                    }
                }
            }
        }
    }
}
