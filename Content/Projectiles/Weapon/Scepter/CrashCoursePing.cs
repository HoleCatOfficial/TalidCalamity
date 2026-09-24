using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using CalamityMod.Buffs.DamageOverTime;
using DestroyerTest.Common;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class CrashCoursePing : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetDefaults()
        {
            Projectile.width = 220;
            Projectile.height = 220;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 30;
            Projectile.tileCollide = false;

            blue = Main.rand.NextBool();
        }


        public override bool PreDraw(ref Color lightColor)
        {
            
            Color c = blue ? new Color(237, 93, 83) : new Color(64, 185, 193);

            if (Projectile.ai[0] % 5 == 0)
            {
                BloomRingSharp Ring = new();
                Ring.Prepare(Projectile.Center, Vector2.Zero, c * 0.2f, 0.1f, 0.001f, 0.3f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring);
            }

            Texture2D Star = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/ShineFlare").Value;
            Main.EntitySpriteDraw(Star, Projectile.Center - Main.screenPosition, null, c with { A = 0 } * Projectile.Opacity, Projectile.ai[0] * 0.2f, Star.Size() / 2, 0.6f, SpriteEffects.None);
            Main.EntitySpriteDraw(DTAssetLib.Swirl.Value, Projectile.Center - Main.screenPosition, null, c with { A = 0 } * Projectile.Opacity, Projectile.ai[0] * 0.1f, DTAssetLib.Swirl.Value.Size() / 2, 0.6f, SpriteEffects.None);
            Main.EntitySpriteDraw(DTAssetLib.Swirl.Value, Projectile.Center - Main.screenPosition, null, OpusColorUtils.Pastel(c, 0.9f) with { A = 0 } * Projectile.Opacity, Projectile.ai[0] * 0.8f, DTAssetLib.Swirl.Value.Size() / 2, 0.2f, SpriteEffects.None);
            
            return false;
        }
        public bool DidTheThing = false;
        bool blue = false;
        public override void AI()
        {
            Color c = blue ? new Color(237, 93, 83) : new Color(64, 185, 193);
            Projectile.ai[0]++;

            Projectile.Opacity -= 0.06f;

            if (DidTheThing == false)
            {
                SoundEngine.PlaySound(new SoundStyle("FranciumCalamityWeapons/Audio/AstralPing") { MaxInstances = 0, PitchVariance = 0.3f });
                SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Item/AstralSlash", 3) { MaxInstances = 0, Volume = 0.2f });

                
              
                DidTheThing = true;
            }

            if (Projectile.timeLeft == 15)
            {
                Opus.RingSpreadProjectile(ModContent.ProjectileType<CrashCourseMeteor>(), 2, Projectile.Center, 1200f, Projectile.damage, 6f, -(1200f / 30f), offset: Main.rand.NextFloat(MathHelper.TwoPi));
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }
    }
}
