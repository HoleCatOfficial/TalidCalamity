using DestroyerTest.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class ProximaThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = new Color(123, 228, 234);
            WidthDim = 40;
            HeightDim = 40;
            DustType = DustID.FireworksRGB;
            DustColor = new Color(123, 228, 234);
            base.SetDefaults();
        }


        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            hitbox.Inflate(30, 30);
        }
    }
}

