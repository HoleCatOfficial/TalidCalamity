using System.Collections.Generic;
using CalamityMod;
using Talid.Content.MeleeWeapons;
using Talid.Content.MeleeWeapons.Flails;
using Talid.Content.MeleeWeapons.TwistedLineage;
using Talid.Content.OrionCrossover;
using Talid.Content.RiftArsenal;
using Terraria;
using Terraria.ModLoader;

namespace TalidCalamity.Common.Items
{
    public class TrueMeleeGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public static List<int> TalidTrueMelee = new List<int>
        {
            ModContent.ItemType<Quixotism>(),
            ModContent.ItemType<Icemourne>(),
            ModContent.ItemType<DarkFireSword>(),
            ModContent.ItemType<SpiritOfJustice>(),
            ModContent.ItemType<Memoriam>(),
            ModContent.ItemType<CoronaBreaker>(),
            ModContent.ItemType<Gargantua>(),
            ModContent.ItemType<Colossus>(),
            ModContent.ItemType<SparkFrostCleaver>(),
            ModContent.ItemType<Malevolence>(),
            ModContent.ItemType<Scorn>(),
            ModContent.ItemType<HeliciteShank>(),
            ModContent.ItemType<RiftHypersabre>(),
            ModContent.ItemType<BlackDiamond>(),
            ModContent.ItemType<SunSaber>(),
            ModContent.ItemType<Sabhati>(),
            ModContent.ItemType<RiftYoyoT1>(),
            ModContent.ItemType<RiftYoyoT2>(),
            ModContent.ItemType<RiftYoyoT3>(),
            ModContent.ItemType<RiftClaymore>(),
            ModContent.ItemType<Committment>(),
        };

        public override void SetDefaults(Item entity)
        {
            if (TalidTrueMelee.Contains(entity.type))
            {
                entity.DamageType = ModContent.GetInstance<TrueMeleeDamageClass>();
            }
        }
    }
}
