using CalamityMod.Items.Potions;
using Talid;
using Terraria.ModLoader;

namespace TalidCalamity.Common
{
    public static class CrossMod
    {
        public const string DTCrossModName = "FranciumMultiCrossMod";
        public static bool DTCrossModLoaded;
        public static Mod DTCrossMod;

        public static void LoadMods()
        {
            DTCrossModLoaded = ModLoader.TryGetMod(DTCrossModName, out Mod CrossMod);
            DTCrossMod = CrossMod;
        }

        public static void UnloadMods()
        {
            DTCrossModLoaded = false;
            DTCrossMod = null;
        }


    }

    public class PotionFlowerSupport : ModSystem
    {
        public override void PostSetupContent()
        {
            ModContent.GetInstance<TalidMod>().Call("RegisterPotionFlowerPotion", "OmegaHealingPotion", ModContent.ItemType<OmegaHealingPotion>(), 300);
            ModContent.GetInstance<TalidMod>().Call("RegisterPotionFlowerPotion", "SupremeHealingPotion", ModContent.ItemType<SupremeHealingPotion>(), 250);
        }
    }
}
