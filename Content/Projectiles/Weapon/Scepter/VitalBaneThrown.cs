using DestroyerTest.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.Projectiles.Weapon.Scepter
{
    public class VitalBaneThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = new Color(159, 202, 172);
            WidthDim = 80;
            HeightDim = 80;
            DustType = DustID.FireworksRGB;
            DustColor = ThemeColor;
            base.SetDefaults();
        }

        public bool Flag1 = false;
        public override void PostAI()
        {
            base.PostAI();
            if (returning)
            {
                if (!Flag1)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<LifeEnergyCrystal>(), 100, 2, Projectile.owner);
                    Flag1 = true;
                }
            }
        }
    }
}

