using CalamityMod.Items.Accessories;
using CalamityMod.Items.Materials;
using Talid.Content.Equips;
using Talid.Content.Tiles.Riftplate;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TalidCalamity.Common.Items
{
    public class CraftingModification : ModSystem
    {
        //Calamity Recipe Code
        public override void AddRecipes()
        {

        }

        public override void PostAddRecipes()
        {
            foreach (Recipe recipe in Main.recipe)
            {
                if (recipe.HasResult<LifeAlloy>())
                {
                    recipe.AddIngredient(ModContent.ItemType<Item_Riftplate>(), 1);
                }

                if (recipe.HasResult<ElementalGauntlet>())
                {
                    recipe.RemoveIngredient(ItemID.FireGauntlet);
                    recipe.AddIngredient<ShimmeringGauntlet>();
                }
            }
        }

    }
}