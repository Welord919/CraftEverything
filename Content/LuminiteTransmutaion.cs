using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CraftEverything.Content.OreReclamation
{
    /// <summary>
    /// Lets players exchange large amounts of lower-tier ores and bars
    /// for the next progression tier. Luminite is reserved for post-Moon Lord.
    /// </summary>
    public class LuminiteTransmutationSystem : ModSystem
    {
        private const int OreConversionCost = 10;
        private const int BarConversionCost = 10;
        private const int ChlorophyteToLuminiteOreCost = 75;
        private const int ChlorophyteToLuminiteBarCost = 50;
        private const int PostPlanteraBarToLuminiteBarCost = 25;

        public override void AddRecipes()
        {
            AddOreTransmutationRecipes();
            AddBarTransmutationRecipes();
            AddFragmentTransmutationRecipes();
        }

        // ============================================================
        // ORE -> NEXT ORE TIER
        // ============================================================

        private static void AddOreTransmutationRecipes()
        {
            // Pre-Hardmode progression.
            AddTierConversions(
                new[] { ItemID.CopperOre, ItemID.TinOre },
                new[] { ItemID.IronOre, ItemID.LeadOre },
                OreConversionCost,
                "AfterEyeOfCthulhu",
                "After defeating the Eye of Cthulhu",
                () => NPC.downedBoss1);

            AddTierConversions(
                new[] { ItemID.IronOre, ItemID.LeadOre },
                new[] { ItemID.SilverOre, ItemID.TungstenOre },
                OreConversionCost,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.SilverOre, ItemID.TungstenOre },
                new[] { ItemID.GoldOre, ItemID.PlatinumOre },
                OreConversionCost,
                "AfterSkeletron",
                "After defeating Skeletron",
                () => NPC.downedBoss3);

            AddTierConversions(
                new[] { ItemID.GoldOre, ItemID.PlatinumOre },
                new[] { ItemID.DemoniteOre, ItemID.CrimtaneOre },
                15,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.DemoniteOre, ItemID.CrimtaneOre },
                new[] { ItemID.Meteorite },
                15,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.Meteorite },
                new[] { ItemID.Hellstone },
                OreConversionCost,
                "AfterSkeletron",
                "After defeating Skeletron",
                () => NPC.downedBoss3);

            // Hardmode progression.
            AddTierConversions(
                new[] { ItemID.Hellstone },
                new[] { ItemID.CobaltOre, ItemID.PalladiumOre },
                OreConversionCost,
                "AfterWallOfFlesh",
                "After defeating the Wall of Flesh",
                () => Main.hardMode);

            AddTierConversions(
                new[] { ItemID.CobaltOre, ItemID.PalladiumOre },
                new[] { ItemID.MythrilOre, ItemID.OrichalcumOre },
                OreConversionCost,
                "AfterFirstMechanicalBoss",
                "After defeating a Mechanical Boss",
                () => NPC.downedMechBossAny);

            AddTierConversions(
                new[] { ItemID.MythrilOre, ItemID.OrichalcumOre },
                new[] { ItemID.AdamantiteOre, ItemID.TitaniumOre },
                OreConversionCost,
                "AfterSecondMechanicalBoss",
                "After defeating two Mechanical Bosses",
                () => CountDefeatedMechanicalBosses() >= 2);

            AddTierConversions(
                new[] { ItemID.AdamantiteOre, ItemID.TitaniumOre },
                new[] { ItemID.ChlorophyteOre },
                OreConversionCost,
                "AfterPlantera",
                "After defeating Plantera",
                () => NPC.downedPlantBoss);

            // Luminite is the final conversion and cannot be made before Moon Lord.
            AddTierConversions(
                new[] { ItemID.ChlorophyteOre },
                new[] { ItemID.LunarOre },
                ChlorophyteToLuminiteOreCost,
                "AfterMoonLord",
                "After defeating Moon Lord",
                () => NPC.downedMoonlord,
                TileID.LunarCraftingStation);
        }

        // ============================================================
        // BARS -> NEXT BAR TIER
        // ============================================================

        private static void AddBarTransmutationRecipes()
        {
            AddTierConversions(
                new[] { ItemID.CopperBar, ItemID.TinBar },
                new[] { ItemID.IronBar, ItemID.LeadBar },
                BarConversionCost,
                "AfterEyeOfCthulhu",
                "After defeating the Eye of Cthulhu",
                () => NPC.downedBoss1);

            AddTierConversions(
                new[] { ItemID.IronBar, ItemID.LeadBar },
                new[] { ItemID.SilverBar, ItemID.TungstenBar },
                BarConversionCost,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.SilverBar, ItemID.TungstenBar },
                new[] { ItemID.GoldBar, ItemID.PlatinumBar },
                BarConversionCost,
                "AfterSkeletron",
                "After defeating Skeletron",
                () => NPC.downedBoss3);

            AddTierConversions(
                new[] { ItemID.GoldBar, ItemID.PlatinumBar },
                new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar },
                15,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar },
                new[] { ItemID.MeteoriteBar },
                15,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu",
                () => NPC.downedBoss2);

            AddTierConversions(
                new[] { ItemID.MeteoriteBar },
                new[] { ItemID.HellstoneBar },
                BarConversionCost,
                "AfterSkeletron",
                "After defeating Skeletron",
                () => NPC.downedBoss3);

            AddTierConversions(
                new[] { ItemID.HellstoneBar },
                new[] { ItemID.CobaltBar, ItemID.PalladiumBar },
                BarConversionCost,
                "AfterWallOfFlesh",
                "After defeating the Wall of Flesh",
                () => Main.hardMode);

            AddTierConversions(
                new[] { ItemID.CobaltBar, ItemID.PalladiumBar },
                new[] { ItemID.MythrilBar, ItemID.OrichalcumBar },
                BarConversionCost,
                "AfterFirstMechanicalBoss",
                "After defeating a Mechanical Boss",
                () => NPC.downedMechBossAny);

            AddTierConversions(
                new[] { ItemID.MythrilBar, ItemID.OrichalcumBar },
                new[] { ItemID.AdamantiteBar, ItemID.TitaniumBar },
                BarConversionCost,
                "AfterSecondMechanicalBoss",
                "After defeating two Mechanical Bosses",
                () => CountDefeatedMechanicalBosses() >= 2);

            AddTierConversions(
                new[] { ItemID.AdamantiteBar, ItemID.TitaniumBar },
                new[] { ItemID.HallowedBar },
                BarConversionCost,
                "AfterAllMechanicalBosses",
                "After defeating all three Mechanical Bosses",
                () => CountDefeatedMechanicalBosses() >= 3);

            AddTierConversions(
                new[] { ItemID.HallowedBar },
                new[] { ItemID.ChlorophyteBar },
                BarConversionCost,
                "AfterPlantera",
                "After defeating Plantera",
                () => NPC.downedPlantBoss);

            AddTierConversions(
                new[] { ItemID.ChlorophyteBar },
                new[] { ItemID.LunarBar },
                ChlorophyteToLuminiteBarCost,
                "AfterMoonLord",
                "After defeating Moon Lord",
                () => NPC.downedMoonlord,
                TileID.LunarCraftingStation);

            AddTierConversions(
                new[] { ItemID.ShroomiteBar, ItemID.SpectreBar },
                new[] { ItemID.LunarBar },
                PostPlanteraBarToLuminiteBarCost,
                "AfterMoonLord",
                "After defeating Moon Lord",
                () => NPC.downedMoonlord,
                TileID.LunarCraftingStation);
        }

        // ============================================================
        // LUMINITE BAR -> LUNAR FRAGMENTS
        // ============================================================

        private static void AddFragmentTransmutationRecipes()
        {
            AddFragmentRecipe(ItemID.FragmentSolar);
            AddFragmentRecipe(ItemID.FragmentVortex);
            AddFragmentRecipe(ItemID.FragmentNebula);
            AddFragmentRecipe(ItemID.FragmentStardust);
        }

        private static void AddFragmentRecipe(int fragmentType)
        {
            LocalizedText requirement = GetConditionText(
                "AfterMoonLord",
                "After defeating Moon Lord");

            Recipe.Create(fragmentType, 4)
                .AddIngredient(ItemID.LunarBar, 1)
                .AddTile(TileID.LunarCraftingStation)
                .AddCondition(requirement, () => NPC.downedMoonlord)
                .AddDecraftCondition(requirement, () => NPC.downedMoonlord)
                .Register();
        }

        // ============================================================
        // SHARED RECIPE HELPERS
        // ============================================================

        private static void AddTierConversions(
            short[] sourceItems,
            short[] resultItems,
            int sourceAmount,
            string conditionKey,
            string conditionDescription,
            Func<bool> condition,
            int station = TileID.Anvils)
        {
            LocalizedText requirement = GetConditionText(
                conditionKey,
                conditionDescription);

            foreach (short sourceItem in sourceItems)
            {
                foreach (short resultItem in resultItems)
                {
                    Recipe.Create(resultItem)
                        .AddIngredient(sourceItem, sourceAmount)
                        .AddTile(station)
                        .AddCondition(requirement, condition)
                        .AddDecraftCondition(requirement, condition)
                        .Register();
                }
            }
        }

        private static LocalizedText GetConditionText(
            string key,
            string fallback)
        {
            return Language.GetOrRegister(
                "Mods.CraftEverything.Conditions." + key,
                () => fallback);
        }

        private static int CountDefeatedMechanicalBosses()
        {
            int count = 0;

            if (NPC.downedMechBoss1)
                count++;

            if (NPC.downedMechBoss2)
                count++;

            if (NPC.downedMechBoss3)
                count++;

            return count;
        }
    }
}
