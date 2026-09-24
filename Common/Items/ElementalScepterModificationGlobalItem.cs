using System.Collections.Generic;
using DestroyerTest.Content.Scepter;
using Terraria;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Common.Items
{
    public class ElementalScepterModificationGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ModContent.ItemType<ElementalScepter>())
            {
                ElementalScepter.RegisterScepterLine(Mod, "[i:FranciumCalamityWeapons/BrimstoneScepter] A Brimstone Flames shot,", tooltips);
            }
        }

        public override void AddRecipes()
        {
            base.AddRecipes();
        }
    }
}