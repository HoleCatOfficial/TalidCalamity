using CalamityMod.Events;
using CalamityMod.Tiles.Abyss;
using Talid.Content.Entities;
using Talid.Content.MeleeWeapons;
using Talid.Content.Projectiles.Boss.TenebrousConstruct;
using TalidCalamity.Content.Equips.AbyssalNeptuneSet;
using TalidCalamity.Content.Melee;
using OpusLib.Content.Helpers;
using Terraria.ModLoader;
using Talid.Content.Scepter;
using TalidCalamity.Content.Projectiles.Weapon.Scepter;
using TalidCalamity.Content.Scepter;
using Microsoft.Xna.Framework;
using Terraria.Localization;


namespace TalidCalamity
{
    public class TalidCalamity : Mod
    {
        public override void Load()
        {
            ChestLootSystem.RegisterChestLoot(
                new ChestID(ModContent.TileType<AbyssTreasureChest>(), 0),
                ModContent.ItemType<AbyssalNeptuneMask>(),
                1,
                rarity: 0.3f
            );
            ChestLootSystem.RegisterChestLoot(
                new ChestID(ModContent.TileType<AbyssTreasureChest>(), 0),
                ModContent.ItemType<AbyssalNeptuneBodyArmor>(),
                1,
                rarity: 0.3f
            );
            ChestLootSystem.RegisterChestLoot(
                new ChestID(ModContent.TileType<AbyssTreasureChest>(), 0),
                ModContent.ItemType<AbyssalNeptuneCuisses>(),
                1,
                rarity: 0.3f
            );

            BossRushEvent.Bosses.Insert(11, new BossRushEvent.Boss(ModContent.NPCType<ConstitutionBoss>(), BossRushEvent.TimeChangeContext.None));
            BossRushEvent.Bosses.Insert(33, new BossRushEvent.Boss(ModContent.NPCType<NightmareRoseBoss>(), BossRushEvent.TimeChangeContext.None));
            BossRushEvent.Bosses.Insert(33, new BossRushEvent.Boss(ModContent.NPCType<WyvernCorpseHead>(), BossRushEvent.TimeChangeContext.None,
                permittedNPCs:
                [
                    ModContent.NPCType<WyvernCorpseBody1>(),
                    ModContent.NPCType<WyvernCorpseBody2>(),
                    ModContent.NPCType<WyvernCorpseBody3>(),
                    ModContent.NPCType<WyvernCorpseLegs>(),
                    ModContent.NPCType<WyvernCorpseTail>(),
                    ModContent.NPCType<SoulOrb>(),
                ]
                ));
            BossRushEvent.Bosses.Insert(44, new BossRushEvent.Boss(ModContent.NPCType<TenebrousConstruct>(), BossRushEvent.TimeChangeContext.None, permittedNPCs: [ModContent.NPCType<KillableChargeSpirit>()]));
        }

        public override void PostSetupContent()
        {
            ElementalScepter.Profiles.Add(new ElementalScepterProfile(this, ModContent.ProjectileType<BrimstoneFlamesShot>(), ModContent.ItemType<BrimstoneScepter>(), Color.Red, Language.GetText("Mods.TalidCalamity.Items.BrimstoneScepter.Profile")));
        }

        public override object Call(params object[] args)
        {
            if (args.Length > 0)
            {
                if ((string)args[0] == "BossRushActive")
                {
                    return BossRushEvent.BossRushActive;
                }
            }
            return base.Call(args);
        }
    }

    public class Calls : ModSystem
    {
        public override void PostSetupContent()
        {
            ModContent.GetInstance<CalamityMod.CalamityMod>().Call("MakeItemExhumable", ModContent.ItemType<Colossus>(), ModContent.ItemType<Deuxième>());
        }
    }
}
