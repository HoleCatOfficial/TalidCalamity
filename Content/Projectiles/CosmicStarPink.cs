using System.Linq;
using BreadLibrary.Core.Utilities;
using CalamityMod.Buffs.DamageOverTime;
using Talid.Common;
using Talid.Common.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using OpusLib.Content.Helpers;

namespace TalidCalamity.Content.Projectiles
{
    public class CosmicStarPink : ModProjectile, IHomingProjectile
    {


        public float DelayTimer;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 50;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        bool IHomingProjectile.TracksNPCs => true;

        bool IHomingProjectile.TracksPlayers => false;

        float IHomingProjectile.HomingTurnSpeed => 44;

        bool IHomingProjectile.UsesHomingAcceleration => true;

        float IHomingProjectile.HomingAccelAmount => 1.04f;

        float IHomingProjectile.HomingMaxAccel => 20f;

        float IHomingProjectile.DetectRadius => 1400;

        bool IHomingProjectile.CanHome => DelayTimer >= 25;

        public override void SetDefaults()
        {
            Projectile.width = 33;
            Projectile.height = 33;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.light = 0.4f;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
        }

        public Color CosmicPink = new Color(217, 46, 223);


        public float trailOffset = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            trailOffset -= 0.04f;


            SpriteBatch spriteBatch = Main.spriteBatch;
            DTUtils Utility = new DTUtils();

            DTTrail.DrawTrail(spriteBatch, DTAssetLib.Streak(10).Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 40, CosmicPink, trailOffset);

            spriteBatch.UseBlendState(BlendState.Additive);

            Opus.DrawGlowOnProj(Projectile, CosmicPink, true);

            Opus.DrawTextureOnProj(DTAssetLib.Star(3), Projectile, OpusColorUtils.Pastel(CosmicPink, 0.5f), true, 0f, 0.9f, 0.9f);

            spriteBatch.ResetToDefault();

            return false;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return DelayTimer >= 25;
        }

        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();
            Lighting.AddLight(Projectile.Center, CosmicPink.ToVector3() * 0.2f);

            Projectile.rotation += (Projectile.velocity.Length() * 0.05f) * Projectile.direction;

            if (DelayTimer < 25)
            {
                DelayTimer += 1;
                return;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GodSlayerInferno>(), 600);
        }


    }
}