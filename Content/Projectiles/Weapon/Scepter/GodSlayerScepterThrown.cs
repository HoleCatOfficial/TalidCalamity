
using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Dusts;
using Talid.Common;
using Talid.Content.Particles;
using Microsoft.Xna.Framework;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Talid.Content.Projectiles.ParentClasses;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class GodSlayerScepterThrown : ThrownScepter
    {
  
        public Color CosmicBlue = new Color(38, 148, 237);
        public Color CosmicPink = new Color(217, 46, 223);
        public override void SetDefaults()
        {
            ThemeColor = new Color(Opus.Sine(CosmicBlue.R, CosmicPink.R), Opus.Sine(CosmicBlue.G, CosmicPink.G), Opus.Sine(CosmicBlue.B, CosmicPink.B));
            WidthDim = 84;
            HeightDim = 84;
            DustType = ModContent.DustType<CosmiliteBarDust>();
        }


        SoundStyle Rot = new SoundStyle("Talid/Assets/Audio/SwordSounds/MagicSwing", 3) with { Volume = 0.75f, PitchVariance = 0.8f, MaxInstances = 0 };
        public override void AI()
        {
            base.AI();
            Player player = Main.player[Projectile.owner];
            Projectile.rotation += 0.8f * Projectile.direction;

            Vector2 dustPoint = Projectile.Center + new Vector2(0, 40);
            dustPoint = dustPoint.RotatedBy(Projectile.rotation - MathHelper.PiOver4);

            Rectangle DustRect = Utils.CenteredRectangle(dustPoint, new Vector2(10, 10));

            Dust.NewDust(DustRect.TopLeft(), DustRect.Width, DustRect.Height, DustID.FireworksRGB, 0f, 0f, 0, CosmicBlue, 0.5f);

            // Generate flying dust effect
            if (Main.rand.NextBool(3))
            {
                if (Main.rand.NextBool(2))
                {
                    StarParticle Star1 = new StarParticle();
                    Star1.Initialize(Projectile.Center, Projectile.velocity * 0.25f, CosmicBlue, 1f);
                    ParticleEngine.BehindProjectiles.Add(Star1);
                }
                else
                {
                    StarParticle Star2 = new StarParticle();
                    Star2.Initialize(Projectile.Center, Projectile.velocity * 0.25f, CosmicPink, 1f);
                    ParticleEngine.BehindProjectiles.Add(Star2);
                }
            }

            if (Main.GameUpdateCount % 10 == 0)
            {
                SoundEngine.PlaySound(Rot, Projectile.Center);
            }

            if (Projectile.ai[2] > 0)
            {
                Projectile.ai[2]--;
            }

      

    
        }

     

        SoundStyle Hit = new SoundStyle("TalidCalamity/Audio/VoidScepterHit") with { Volume = 0.75f, PitchVariance = 0.8f };

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (Projectile.ai[2] <= 0)
            {
                SoundEngine.PlaySound(Hit, target.Center);
                int PinkOrBlue = Main.rand.NextBool(2) ? ModContent.ProjectileType<CosmicStarPink>() : ModContent.ProjectileType<CosmicStarBlue>();
                Opus.RadialSpreadProjectile(PinkOrBlue, 12, target.Center, Projectile.damage / 4, 0, 8, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                Projectile.ai[2] = 20;
            }
        }
    }
}


