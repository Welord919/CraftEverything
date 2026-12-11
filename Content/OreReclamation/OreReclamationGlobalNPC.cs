
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.OreReclamation
{
    public class OreReclamationGlobalNPC : GlobalNPC
    {
        private const int NormalAltarProgression = 3;

        public override void OnKill(NPC npc)
        {
            // Only the server or single-player should create drops.
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Worm segments and other linked body parts should not
            // independently generate additional drops.
            if (npc.realLife >= 0 && npc.realLife != npc.whoAmI)
                return;

            if (OreReclamationTiers.IsLunarPillarStructure(npc.type))
                return;

            if (ShouldIgnoreNPC(npc))
                return;

            // Find the highest accessory tier worn by someone who
            // participated in killing this NPC.
            int accessoryTier = GetParticipatingAccessoryTier(npc);

            if (accessoryTier <= 0)
                return;

            // --------------------------------------------------------
            // LUNAR PILLAR ENEMIES
            // --------------------------------------------------------

            if (OreReclamationTiers.TryGetLunarPillarFragment(
                npc.type, out int fragmentType))
            {
                // Only the Celestial accessory enables these rewards.
                if (accessoryTier < 3)
                    return;

                // Exactly 25% chance for a special reward.
                if (Main.rand.Next(100) >= 25)
                    return;

                // Fragments remain available throughout the pillar event.
                // Luminite is only added to the reward pool after three of
                // the four pillars have been defeated, so it cannot be farmed
                // from the opening stages of the event.
                int rewardType = fragmentType;

                if (GetDefeatedPillarCount() >= 3 && Main.rand.Next(2) == 0)
                    rewardType = ItemID.LunarOre;

                int stack = Main.rand.Next(1, 3);

                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.Hitbox,
                    rewardType,
                    stack);

                return;
            }

            // --------------------------------------------------------
            // DETERMINE MAXIMUM ACCESSIBLE ORE TIER
            // --------------------------------------------------------

            int maximumTier =
                OreReclamationTiers.GetMaximumOreTier(accessoryTier);

            // --------------------------------------------------------
            // BOSS DROPS - BARS
            // --------------------------------------------------------

            if (OreReclamationTiers.IsBossNPC(npc))
            {
                int bossTier =
                    OreReclamationTiers.GetBossOreTier(npc);

                if (bossTier > maximumTier)
                    return;

                OreReclamationTiers.GetBossStackRange(
                    npc,
                    out int minimumStack,
                    out int maximumStack);

                DropThreeIndependentRolls(
                    npc,
                    bossTier,
                    maximumTier,
                    true,
                    minimumStack,
                    maximumStack);

                return;
            }

            // --------------------------------------------------------
            // NORMAL ENEMY DROPS - ORES
            // --------------------------------------------------------

            int enemyTier =
                OreReclamationTiers.GetEnemyOreTier(npc);

            if (enemyTier > maximumTier)
                return;

            OreReclamationTiers.GetEnemyStackRange(
                npc,
                out int enemyMinimum,
                out int enemyMaximum);

            DropThreeIndependentRolls(
                npc,
                enemyTier,
                maximumTier,
                false,
                enemyMinimum,
                enemyMaximum);
        }

        private static int GetDefeatedPillarCount()
        {
            int count = 0;

            if (NPC.downedTowerSolar)
                count++;

            if (NPC.downedTowerVortex)
                count++;

            if (NPC.downedTowerNebula)
                count++;

            if (NPC.downedTowerStardust)
                count++;

            return count;
        }

        // ============================================================
        // WORLD PROGRESSION RESTRICTIONS
        // ============================================================

        private static bool CanDropByWorldProgression(int itemType)
        {
            // Preserve the original behavior when disabled.
            if (!ModContent.GetInstance<Config>()
                .RespectOreProgression)
            {
                return true;
            }

            // Progression stops scaling after the normal three altars.
            int altarProgress = WorldGen.altarCount;

            if (altarProgress < 0)
                altarProgress = 0;

            if (altarProgress > NormalAltarProgression)
                altarProgress = NormalAltarProgression;

            switch (itemType)
            {
                // ----------------------------------------------------
                // FIRST HARDMODE ORE TIER
                // Requires 1 altar.
                // ----------------------------------------------------

                case ItemID.CobaltOre:
                case ItemID.PalladiumOre:

                case ItemID.CobaltBar:
                case ItemID.PalladiumBar:

                    return altarProgress >= 1;

                // ----------------------------------------------------
                // SECOND HARDMODE ORE TIER
                // Requires 2 altars.
                // ----------------------------------------------------

                case ItemID.MythrilOre:
                case ItemID.OrichalcumOre:

                case ItemID.MythrilBar:
                case ItemID.OrichalcumBar:

                    return altarProgress >= 2;

                // ----------------------------------------------------
                // THIRD HARDMODE ORE TIER
                // Requires 3 altars.
                // ----------------------------------------------------

                case ItemID.AdamantiteOre:
                case ItemID.TitaniumOre:

                case ItemID.AdamantiteBar:
                case ItemID.TitaniumBar:

                    return altarProgress >= 3;

                // ----------------------------------------------------
                // CHLOROPHYTE
                // Requires Plantera to be defeated.
                // ----------------------------------------------------

                case ItemID.ChlorophyteOre:
                case ItemID.ChlorophyteBar:

                    return NPC.downedPlantBoss;
            }

            // Other rewards are not restricted by these rules.
            return true;
        }

        // ============================================================
        // PARTICIPANT CHECK
        // ============================================================

        private static int GetParticipatingAccessoryTier(NPC npc)
        {
            int highestTier = 0;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];

                if (!player.active)
                    continue;

                bool participated = false;

                if (i < npc.playerInteraction.Length &&
                    npc.playerInteraction[i])
                {
                    participated = true;
                }

                // Also check the last player to damage the NPC.
                if (npc.lastInteraction == i)
                    participated = true;

                if (!participated)
                    continue;

                int playerTier = player
                    .GetModPlayer<OreReclamationPlayer>()
                    .ReclamationTier;

                if (playerTier > highestTier)
                    highestTier = playerTier;
            }

            return highestTier;
        }

        // ============================================================
        // NPC EXCLUSIONS
        // ============================================================

        private static bool ShouldIgnoreNPC(NPC npc)
        {
            if (npc.friendly)
                return true;

            if (npc.townNPC)
                return true;

            if (npc.SpawnedFromStatue)
                return true;

            if (OreReclamationTiers.IsBossPart(npc.type))
                return true;

            if (npc.type == NPCID.TargetDummy)
                return true;

            if (npc.type >= 0 &&
                npc.type < NPCID.Sets.CountsAsCritter.Length)
            {
                if (NPCID.Sets.CountsAsCritter[npc.type])
                    return true;
            }

            if (npc.type >= 0 &&
                npc.type < NPCID.Sets.ProjectileNPC.Length)
            {
                if (NPCID.Sets.ProjectileNPC[npc.type])
                    return true;
            }

            if (npc.type >= 0 &&
                npc.type < NPCID.Sets.TownCritter.Length)
            {
                if (NPCID.Sets.TownCritter[npc.type])
                    return true;
            }

            return false;
        }

        // ============================================================
        // INDEPENDENT DROP ROLLS
        // ============================================================

        private static void DropThreeIndependentRolls(
            NPC npc,
            int baseTier,
            int maximumTier,
            bool dropBars,
            int minimumStack,
            int maximumStack)
        {
            // --------------------------------------------------------
            // 50% BASE TIER
            // --------------------------------------------------------

            TryDropTier(
                npc,
                baseTier,
                maximumTier,
                dropBars,
                50,
                minimumStack,
                maximumStack);

            // --------------------------------------------------------
            // 10% ONE TIER HIGHER
            // --------------------------------------------------------

            TryDropTier(
                npc,
                baseTier + 1,
                maximumTier,
                dropBars,
                10,
                minimumStack,
                maximumStack);

            // --------------------------------------------------------
            // 5% TWO TIERS HIGHER
            // --------------------------------------------------------

            TryDropTier(
                npc,
                baseTier + 2,
                maximumTier,
                dropBars,
                5,
                minimumStack,
                maximumStack);
        }

        // ============================================================
        // INDIVIDUAL ORE DROP
        // ============================================================

        private static void TryDropTier(
            NPC npc,
            int tier,
            int maximumTier,
            bool dropBars,
            int chance,
            int minimumStack,
            int maximumStack)
        {
            // Do not allow an accessory to produce tiers above
            // its progression limit.
            if (tier < 0 || tier > maximumTier)
                return;

            int itemType = dropBars
                ? OreReclamationTiers.GetBarItem(tier)
                : OreReclamationTiers.GetOreItem(tier);

            if (itemType <= ItemID.None)
                return;

            // Check world progression BEFORE rolling the drop.
            // Prevents unauthorized ores and bars from dropping.
            if (!CanDropByWorldProgression(itemType))
                return;

            if (Main.rand.Next(100) >= chance)
                return;

            int stack = Main.rand.Next(
                minimumStack,
                maximumStack + 1);

            Item.NewItem(
                npc.GetSource_Loot(),
                npc.Hitbox,
                itemType,
                stack);
        }
    }
}
