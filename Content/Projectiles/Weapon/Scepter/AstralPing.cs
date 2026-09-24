using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Buffs.StatDebuffs;
using CalamityMod.Dusts;
using CalamityMod.NPCs.Astral;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Projectiles.Ranged;
using DestroyerTest.Common;
using DestroyerTest.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class AstralPing : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetDefaults()
        {
            Projectile.width = 220;
            Projectile.height = 220;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            blue = Main.rand.NextBool();
        }

        public bool DidTheThing = false;
        bool blue = false;
        public override void AI()
        {
            Color c = blue ? new Color(237, 93, 83) : new Color(64, 185, 193);
            if (DidTheThing == false)
            {
                SoundEngine.PlaySound(new SoundStyle("FranciumCalamityWeapons/Audio/AstralPing") { MaxInstances = 0, PitchVariance = 0.3f });
                SoundEngine.PlaySound(new SoundStyle("CalamityMod/Sounds/Item/AstralSlash", 3) { MaxInstances = 0, Volume = 0.2f });


                FlatStar Star = new();
                Star.Prepare(Projectile.Center, Vector2.Zero, c, 1f);
                ParticleEngine.Particles.Add(Star);

                BloomRingSharp Ring = new();
                Ring.Prepare(Projectile.Center, Vector2.Zero, c, 0.1f, 0.001f, 1f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring);

                BloomRingSharp Ring2 = new();
                Ring2.Prepare(Projectile.Center, Vector2.Zero, c, 0.1f, 0.01f, 0.6f, BlendState.Additive);
                ParticleEngine.Particles.Add(Ring2);

                for (int i = 0; i < 15; i++)
                {
                    PixelParticle Fx = new();
                    Fx.Initialize(Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), c, 2f);
                    ParticleEngine.Particles.Add(Fx);
                }

                Opus.RadialSpreadProjectile(ModContent.ProjectileType<AstralPingCrystal>(), 5, Projectile.Center, Projectile.damage / 3, 3, 4f, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                DidTheThing = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 600);
        }
    }

    public class AstralPingCrystal : ModProjectile, ILocalizedModType, IModType
    {
        public new string LocalizationCategory => "Projectiles.Classless";

        public override string Texture => "CalamityMod/Projectiles/Boss/AstralFlame";

        public override void SetStaticDefaults()
        {
            Main.projFrames[base.Type] = 4;
            ProjectileID.Sets.TrailCacheLength[base.Type] = 8;
            ProjectileID.Sets.TrailingMode[base.Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = false;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }

        public override void OnKill(int timeLeft)
        {
            bool flag = Main.rand.NextBool();
            float num = Main.rand.NextFloat(0f, MathF.PI * 2f);
            for (float num2 = 0f; num2 < MathF.PI * 2f; num2 += 0.05f)
            {
                flag = !flag;
                Vector2 value = num2.ToRotationVector2() * (2f + (float)(Math.Sin(num + num2 * 3f) + 1.0) * 2.5f) * Main.rand.NextFloat(0.95f, 1.05f);
                Dust.NewDustPerfect(base.Projectile.Center, flag ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>(), value).customData = 0.025f;
            }

            for (int i = 0; i < Main.rand.Next(5, 9); i++)
            {
                Dust.NewDustPerfect(base.Projectile.Center, ModContent.DustType<AstralChunkDust>());
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(Math.Max((int)lightColor.R, 150), Math.Max((int)lightColor.G, 150), Math.Max((int)lightColor.B, 150));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            CalamityUtils.DrawAfterimagesCentered(base.Projectile, ProjectileID.Sets.TrailingMode[base.Type], lightColor);
            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.Kill();
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 240);
        }

        public override void AI()
        {
            base.Projectile.frameCounter++;
            if (base.Projectile.frameCounter > 5)
            {
                base.Projectile.frameCounter = 0;
                base.Projectile.frame++;
                if (base.Projectile.frame > 3)
                {
                    base.Projectile.frame = 0;
                }
            }

            base.Projectile.rotation = base.Projectile.velocity.ToRotation();
            if (base.Projectile.Center.Y > base.Projectile.ai[0])
            {
                base.Projectile.tileCollide = true;
            }

            Vector2 velocity = base.Projectile.velocity;
            velocity.Normalize();
            velocity *= 32f;
            Vector2 vector = base.Projectile.Center + velocity;
            Vector2 vector2 = new Vector2(base.Projectile.velocity.Y, 0f - base.Projectile.velocity.X);
            vector2.Normalize();
            bool flag = Main.time % 2.0 == 0.0;
            int num = ModContent.DustType<AstralBlue>();
            int num2 = ModContent.DustType<AstralOrange>();
            base.Projectile.ai[1] += 0.3141f;
            Vector2 vector3 = vector2 * (float)Math.Sin(base.Projectile.ai[1]) * 6f;
            Dust dust = Dust.NewDustPerfect(vector + vector3, flag ? num : num2, vector2 * Main.rand.NextFloat(2.3f, 3.5f));
            Dust dust2 = Dust.NewDustPerfect(vector - vector3, flag ? num2 : num, -vector2 * Main.rand.NextFloat(2.3f, 3.5f));
            dust.customData = (dust2.customData = 0.035f);
            if (Main.rand.NextBool(30))
            {
                Dust.NewDustPerfect(base.Projectile.Center, ModContent.DustType<AstralChunkDust>()).velocity *= 0.3f;
            }
        }
    }
}
