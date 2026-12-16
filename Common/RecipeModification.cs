using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talid.Common;
using Talid.Content.Equips;
using TalidCalamity.Content.Equips;
using Terraria;
using Terraria.ModLoader;

namespace TalidCalamity.Common
{
    public class RecipeModification : ModSystem
    {
        [JITWhenModsEnabled(DTCrossMod.CallOfVoidName)]
        void VisionOfNilCompat()
        {
            foreach (Recipe recipe in Main.recipe)
            {
                if (recipe.HasResult<VisionOfNil>())
                {
                    if (recipe.HasIngredient<ShadeHeart>())
                    {
                        recipe.RemoveIngredient(ModContent.ItemType<ShadeHeart>());
                        recipe.AddIngredient(ModContent.ItemType<UnfathomableConglomeration>());
                    }
                }
            }
        }
        public override void PostAddRecipes()
        {
            if (DTCrossMod.CallOfVoidIsLoaded)
            {
                VisionOfNilCompat();
            }
        }
    }
}
