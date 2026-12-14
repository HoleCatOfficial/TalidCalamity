using Talid.Content.Projectiles.ParentClasses;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace TalidCalamity.Content.Projectiles.Weapon.Scepter
{
    public class VictideScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.White;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.Mud;
            base.SetDefaults();
        }
    }
}

