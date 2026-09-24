using DestroyerTest.Content.Entities;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace FranciumCalamityWeapons.Content.CalLoreItems
{
    public class CalLoreDrops : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == ModContent.NPCType<NightmareRoseBoss>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<NightmareRoseLore>(), 1, 1, 1));
            }

            if (npc.type == ModContent.NPCType<WyvernCorpseHead>())
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WyvernCorpseLore>(), 1, 1, 1));
            }
        }
    }
}
