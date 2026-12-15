using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using CalamityMod.Projectiles.Typeless;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class GrandiosityThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.DeepSkyBlue;
            WidthDim = 62;
            HeightDim = 62;
            DustType = DustID.Electric;
            base.SetDefaults();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

        }

        public override void OnReturn()
        {
            base.OnReturn();

        }

    }
}

