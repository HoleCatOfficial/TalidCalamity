using TalidCalamity.Content.Buffs;
using TalidCalamity.Content.Equips;
using Microsoft.Xna.Framework;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles
{
    public class SilvaAttendant : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.FloatInFrontPet;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Generic;
        }

        private void AnimateProjectile()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;
                }
            }
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
            AnimateProjectile();

            if (player.HasBuff<SilvaAttendantBuff>())
            {
                Projectile.timeLeft = 60;
            }

            
            if (player.TryGetModPlayer<SilvaCrownPlayer>(out var Crown))
            {
                if (Crown.Active && Crown.counter % 90 == 0 && Crown.counter > 0)
                {
                    SoundEngine.PlaySound(SoundID.Item160 with { Pitch = 0.6f }, Projectile.Center);

                    Opus.RingSpreadProjectile(ModContent.ProjectileType<SilvaHeart>(), 3, Projectile.Center, 30, 100, 16, 3, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                }

                if (!Crown.Offsense)
                {
                    player.endurance += 0.1f;
                }
            }
            

            Vector2 playerPos = player.Center;
            Vector2 direction = playerPos - Projectile.Center;
            if (direction.Length() > 200f)
            {
                direction.Normalize();
                Projectile.velocity = direction * 6f;
            }


        }
    }
}