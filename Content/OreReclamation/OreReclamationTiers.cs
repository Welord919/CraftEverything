using System.Collections.Generic;

using Terraria;
using Terraria.ID;

namespace CraftEverything.Content.OreReclamation
{
    public static class OreReclamationTiers
    {
        // ============================================================
        // ORE TIER DEFINITIONS
        // ============================================================

        public const int CopperTier = 0;
        public const int IronTier = 1;
        public const int SilverTier = 2;
        public const int GoldTier = 3;
        public const int EvilOreTier = 4;
        public const int HellstoneTier = 5;
        public const int CobaltTier = 6;
        public const int MythrilTier = 7;
        public const int AdamantiteTier = 8;
        public const int ChlorophyteTier = 9;
        public const int LuminiteTier = 10;


        // ============================================================
        // PROGRESSION OVERRIDES
        // ============================================================

        /// <summary>
        /// Allows one NPC type to have a different ore tier
        /// depending on how far the world has progressed.
        ///
        /// PreHardmodeTier:
        /// Used before entering Hardmode.
        ///
        /// HardmodeTier:
        /// Used after defeating Wall of Flesh.
        ///
        /// PostPlanteraTier:
        /// Used after defeating Plantera.
        /// </summary>
        private sealed class ProgressionProfile
        {
            public int PreHardmodeTier;
            public int HardmodeTier;
            public int PostPlanteraTier;

            public ProgressionProfile(
                int preHardmode,
                int hardmode,
                int postPlantera)
            {
                PreHardmodeTier = preHardmode;
                HardmodeTier = hardmode;
                PostPlanteraTier = postPlantera;
            }

            public int GetCurrentTier()
            {
                if (NPC.downedPlantBoss)
                    return PostPlanteraTier;

                if (Main.hardMode)
                    return HardmodeTier;

                return PreHardmodeTier;
            }
        }


        private static readonly Dictionary<int, ProgressionProfile>
            ProgressionOverrides =
                new Dictionary<int, ProgressionProfile>
                {
                    // ------------------------------------------------
                    // ZOMBIES AND ZOMBIE-LIKE ENEMIES
                    // ------------------------------------------------

                    // Individual Zombie NPC type.
                    { NPCID.Zombie,
                        new ProgressionProfile(0, 6, 9) },

                    // ------------------------------------------------
                    // SKELETONS
                    // ------------------------------------------------

                    { NPCID.Skeleton,
                        new ProgressionProfile(1, 7, 9) },

                    // ------------------------------------------------
                    // OTHER ENEMIES THAT BECOME MORE VALUABLE
                    // ------------------------------------------------

                    { NPCID.DemonEye,
                        new ProgressionProfile(0, 6, 8) },

                    { NPCID.CaveBat,
                        new ProgressionProfile(0, 6, 8) },

                    { NPCID.AngryBones,
                        new ProgressionProfile(1, 7, 9) },

                    { NPCID.UndeadMiner,
                        new ProgressionProfile(2, 7, 9) },

                    { NPCID.Hellbat,
                        new ProgressionProfile(4, 7, 9) },

                    { NPCID.Demon,
                        new ProgressionProfile(5, 7, 9) },

                    { NPCID.VoodooDemon,
                        new ProgressionProfile(5, 7, 9) },

                    { NPCID.Nymph,
                        new ProgressionProfile(3, 7, 9) },

                    { NPCID.LostGirl,
                        new ProgressionProfile(3, 7, 9) },

                    { NPCID.Wraith,
                        new ProgressionProfile(6, 7, 8) },

                    { NPCID.PossessedArmor,
                        new ProgressionProfile(6, 7, 8) },

                    { NPCID.Mimic,
                        new ProgressionProfile(6, 7, 9) }
                };


        /// <summary>
        /// Register an NPC progression override.
        ///
        /// Example:
        /// RegisterProgressionOverride(
        ///     NPCID.BlueSlime,
        ///     CopperTier,
        ///     CobaltTier,
        ///     ChlorophyteTier);
        ///
        /// This makes the same NPC type progress through
        /// three ore tiers as the world advances.
        /// </summary>
        public static void RegisterProgressionOverride(
            int npcType,
            int preHardmodeTier,
            int hardmodeTier,
            int postPlanteraTier)
        {
            ProgressionOverrides[npcType] =
                new ProgressionProfile(
                    ClampTier(preHardmodeTier),
                    ClampTier(hardmodeTier),
                    ClampTier(postPlanteraTier));
        }


        private static int ClampTier(int tier)
        {
            if (tier < CopperTier)
                return CopperTier;

            if (tier > LuminiteTier)
                return LuminiteTier;

            return tier;
        }


        // ============================================================
        // NORMAL ENEMY PRE-HARDMODE TIERS
        // ============================================================

        private static readonly Dictionary<int, int>
            PreHardmodeEnemyTiers =
                new Dictionary<int, int>
                {
                    // ------------------------------------------------
                    // COMMON - COPPER / TIN
                    // ------------------------------------------------

                    { NPCID.BlueSlime, CopperTier },
                    { NPCID.GreenSlime, CopperTier },
                    { NPCID.RedSlime, CopperTier },
                    { NPCID.PurpleSlime, CopperTier },
                    { NPCID.YellowSlime, CopperTier },

                    { NPCID.ServantofCthulhu, CopperTier },

                    // ------------------------------------------------
                    // UNCOMMON - IRON / LEAD
                    // ------------------------------------------------

                    { NPCID.EaterofSouls, IronTier },
                    { NPCID.Crimera, IronTier },
                    { NPCID.Antlion, IronTier },
                    { NPCID.Piranha, IronTier },
                    { NPCID.AngryBones, IronTier },
                    { NPCID.BloodCrawler, IronTier },
                    { NPCID.BloodFeeder, IronTier },
                    { NPCID.WallCreeper, IronTier },
                    { NPCID.JungleBat, IronTier },
                    { NPCID.Hornet, IronTier },

                    // ------------------------------------------------
                    // RARE - SILVER / TUNGSTEN
                    // ------------------------------------------------

                    { NPCID.BoneSerpentHead, SilverTier },
                    { NPCID.UndeadViking, SilverTier },
                    { NPCID.ManEater, SilverTier },
                    { NPCID.Vulture, SilverTier },
                    { NPCID.MossHornet, SilverTier },
                    { NPCID.Mummy, SilverTier },
                    { NPCID.LightMummy, SilverTier },

                    // ------------------------------------------------
                    // VERY RARE - GOLD / PLATINUM
                    // ------------------------------------------------

                    { NPCID.Tim, GoldTier },
                    { NPCID.RuneWizard, GoldTier },

                    // ------------------------------------------------
                    // UNDERWORLD
                    // ------------------------------------------------

                    { NPCID.LavaSlime, HellstoneTier },
                    { NPCID.FireImp, HellstoneTier },
                    { NPCID.HellArmoredBones, HellstoneTier }
                };


        // ============================================================
        // HARDMODE ENEMY TIERS
        // ============================================================

        private static readonly Dictionary<int, int>
            HardmodeEnemyTiers =
                new Dictionary<int, int>
                {
                    // ------------------------------------------------
                    // COBALT / PALLADIUM
                    // ------------------------------------------------

                    { NPCID.Wraith, CobaltTier },
                    { NPCID.PossessedArmor, CobaltTier },
                    { NPCID.GiantBat, CobaltTier },

                    // ------------------------------------------------
                    // MYTHRIL / ORICHALCUM
                    // ------------------------------------------------

                    { NPCID.Clinger, MythrilTier },
                    { NPCID.Corruptor, MythrilTier },
                    { NPCID.IlluminantBat, MythrilTier },
                    { NPCID.IlluminantSlime, MythrilTier },
                    { NPCID.ChaosElemental, MythrilTier },
                    { NPCID.IchorSticker, MythrilTier },
                    { NPCID.Mimic, MythrilTier },

                    // ------------------------------------------------
                    // ADAMANTITE / TITANIUM
                    // ------------------------------------------------

                    { NPCID.GiantTortoise, AdamantiteTier },
                    { NPCID.RedDevil, AdamantiteTier },
                    { NPCID.IceGolem, AdamantiteTier },
                    { NPCID.SandElemental, AdamantiteTier },
                    { NPCID.Derpling, AdamantiteTier }
                };


        // ============================================================
        // POST-PLANTERA ENEMY TIERS
        // ============================================================

        private static readonly Dictionary<int, int>
            PostPlanteraEnemyTiers =
                new Dictionary<int, int>
                {
                    // ------------------------------------------------
                    // CHLOROPHYTE
                    // ------------------------------------------------

                    { NPCID.Mothron, ChlorophyteTier },

                    // Dungeon enemies.
                    { NPCID.Paladin, ChlorophyteTier },
                    { NPCID.BoneLee, ChlorophyteTier },
                    { NPCID.Necromancer, ChlorophyteTier },
                    { NPCID.NecromancerArmored, ChlorophyteTier },
                    { NPCID.TacticalSkeleton, ChlorophyteTier },
                    { NPCID.Nailhead, ChlorophyteTier },
                    { NPCID.DungeonSpirit, ChlorophyteTier },
                    { NPCID.RaggedCaster, ChlorophyteTier },
                    { NPCID.RaggedCasterOpenCoat, ChlorophyteTier },
                    { NPCID.SkeletonSniper, ChlorophyteTier },
                    { NPCID.SkeletonCommando, ChlorophyteTier },

                    { NPCID.BlueArmoredBones, ChlorophyteTier },
                    { NPCID.RustyArmoredBonesAxe, ChlorophyteTier },
                    { NPCID.RustyArmoredBonesFlail, ChlorophyteTier },
                    { NPCID.RustyArmoredBonesSword, ChlorophyteTier },
                    { NPCID.RustyArmoredBonesSwordNoArmor, ChlorophyteTier }
                };


        // ============================================================
        // BOSS ORE TIERS
        // ============================================================

        public static int GetBossOreTier(NPC npc)
        {
            switch (npc.type)
            {
                // ----------------------------------------------------
                // PRE-HARDMODE
                // ----------------------------------------------------

                case NPCID.KingSlime:
                    return CopperTier;

                case NPCID.EyeofCthulhu:
                    return IronTier;

                case NPCID.EaterofWorldsHead:
                case NPCID.BrainofCthulhu:
                    return EvilOreTier;

                case NPCID.QueenBee:
                    return SilverTier;

                case NPCID.SkeletronHead:
                case NPCID.Deerclops:
                    return GoldTier;

                case NPCID.DungeonGuardian:
                case NPCID.WallofFlesh:
                    return HellstoneTier;


                // ----------------------------------------------------
                // HARDMODE
                // ----------------------------------------------------

                case NPCID.QueenSlimeBoss:
                    return CobaltTier;

                case NPCID.TheDestroyer:
                case NPCID.Retinazer:
                case NPCID.Spazmatism:
                    return MythrilTier;

                case NPCID.SkeletronPrime:
                    return AdamantiteTier;


                // ----------------------------------------------------
                // POST-PLANTERA
                // ----------------------------------------------------

                case NPCID.Plantera:
                case NPCID.Golem:
                case NPCID.DukeFishron:
                case NPCID.HallowBoss:
                case NPCID.CultistBoss:
                case NPCID.MartianSaucer:
                case NPCID.Pumpking:
                case NPCID.MourningWood:
                case NPCID.IceQueen:
                case NPCID.Everscream:
                case NPCID.SantaNK1:
                case NPCID.PirateShip:
                    return ChlorophyteTier;


                // ----------------------------------------------------
                // MOON LORD
                // ----------------------------------------------------

                case NPCID.MoonLordCore:
                    return LuminiteTier;
            }

            // Fallback for bosses added by other mods or bosses
            // that are not explicitly listed above.
            if (NPC.downedPlantBoss)
                return ChlorophyteTier;

            if (Main.hardMode)
                return MythrilTier;

            return GoldTier;
        }


        // ============================================================
        // ENEMY ORE TIER RESOLUTION
        // ============================================================

        public static int GetEnemyOreTier(NPC npc)
        {
            int type = npc.type;

            // --------------------------------------------------------
            // EXACT NPC PROGRESSION OVERRIDES
            // --------------------------------------------------------

            if (ProgressionOverrides.TryGetValue(
                type, out ProgressionProfile profile))
            {
                return profile.GetCurrentTier();
            }

            // --------------------------------------------------------
            // NPC FAMILIES THAT SCALE WITH WORLD PROGRESSION
            // --------------------------------------------------------

            // All vanilla zombie variants.
            if (IsSetMember(NPCID.Sets.Zombies, type))
            {
                if (NPC.downedPlantBoss)
                    return ChlorophyteTier;

                if (Main.hardMode)
                    return CobaltTier;

                return CopperTier;
            }

            // All vanilla skeleton variants.
            if (IsSetMember(NPCID.Sets.Skeletons, type))
            {
                if (NPC.downedPlantBoss)
                    return ChlorophyteTier;

                if (Main.hardMode)
                    return MythrilTier;

                return IronTier;
            }

            // Demon Eye family.
            if (IsSetMember(NPCID.Sets.DemonEyes, type))
            {
                if (NPC.downedPlantBoss)
                    return AdamantiteTier;

                if (Main.hardMode)
                    return CobaltTier;

                return CopperTier;
            }

            // --------------------------------------------------------
            // POST-PLANTERA ENEMIES
            // --------------------------------------------------------

            if (NPC.downedPlantBoss &&
                PostPlanteraEnemyTiers.TryGetValue(
                    type, out int postPlanteraTier))
            {
                return postPlanteraTier;
            }

            // --------------------------------------------------------
            // HARDMODE ENEMIES
            // --------------------------------------------------------

            if (Main.hardMode &&
                HardmodeEnemyTiers.TryGetValue(
                    type, out int hardmodeTier))
            {
                return hardmodeTier;
            }

            // --------------------------------------------------------
            // PRE-HARDMODE ENEMIES
            // --------------------------------------------------------

            if (!Main.hardMode &&
                PreHardmodeEnemyTiers.TryGetValue(
                    type, out int preHardmodeTier))
            {
                return preHardmodeTier;
            }

            // --------------------------------------------------------
            // DYNAMIC FALLBACK
            // --------------------------------------------------------

            // Any enemy not listed above is still included.
            // Its health, damage, and Analyzer rarity determine
            // which tier it receives.

            if (Main.hardMode)
            {
                if (NPC.downedPlantBoss)
                {
                    if (npc.rarity >= 4 ||
                        npc.lifeMax >= 6000 ||
                        npc.damage >= 100)
                    {
                        return ChlorophyteTier;
                    }

                    if (npc.rarity >= 2 ||
                        npc.lifeMax >= 2000 ||
                        npc.damage >= 60)
                    {
                        return AdamantiteTier;
                    }

                    return CobaltTier;
                }

                if (npc.rarity >= 4 ||
                    npc.lifeMax >= 6000 ||
                    npc.damage >= 100)
                {
                    return AdamantiteTier;
                }

                if (npc.rarity >= 2 ||
                    npc.lifeMax >= 2000 ||
                    npc.damage >= 60)
                {
                    return MythrilTier;
                }

                return CobaltTier;
            }

            // Pre-Hardmode fallback.
            if (npc.rarity >= 4 ||
                npc.lifeMax >= 1000 ||
                npc.damage >= 50)
            {
                return GoldTier;
            }

            if (npc.rarity >= 2 ||
                npc.lifeMax >= 300 ||
                npc.damage >= 30)
            {
                return SilverTier;
            }

            if (npc.rarity >= 1)
                return IronTier;

            return CopperTier;
        }


        private static bool IsSetMember(bool[] set, int npcType)
        {
            return npcType >= 0 &&
                   npcType < set.Length &&
                   set[npcType];
        }


        // ============================================================
        // ACCESSORY TIER LIMITS
        // ============================================================

        public static int GetMaximumOreTier(int accessoryTier)
        {
            switch (accessoryTier)
            {
                case 1:
                    return HellstoneTier;

                case 2:
                    return ChlorophyteTier;

                case 3:
                    return LuminiteTier;

                default:
                    return -1;
            }
        }


        // ============================================================
        // ENEMY STACK AMOUNTS
        // ============================================================

        public static void GetEnemyStackRange(
            NPC npc,
            out int minimum,
            out int maximum)
        {
            // Analyzer rarity controls the reward size.
            //
            // 0 = Common
            // 1 = Uncommon
            // 2 = Rare
            // 3 = Very Rare
            // 4+ = Extremely Rare

            if (npc.rarity >= 4)
            {
                minimum = 20;
                maximum = 25;
            }
            else if (npc.rarity == 3)
            {
                minimum = 15;
                maximum = 20;
            }
            else if (npc.rarity == 2)
            {
                minimum = 10;
                maximum = 15;
            }
            else if (npc.rarity == 1)
            {
                minimum = 5;
                maximum = 10;
            }
            else
            {
                minimum = 1;
                maximum = 5;
            }
        }


        // ============================================================
        // BOSS STACK AMOUNTS
        // ============================================================

        public static void GetBossStackRange(
            NPC npc,
            out int minimum,
            out int maximum)
        {
            // Moon Lord.
            if (npc.type == NPCID.MoonLordCore)
            {
                minimum = 30;
                maximum = 40;
                return;
            }

            // Wall of Flesh.
            if (npc.type == NPCID.WallofFlesh)
            {
                minimum = 15;
                maximum = 20;
                return;
            }

            // Plantera and later bosses.
            if (npc.type == NPCID.Plantera ||
                npc.type == NPCID.Golem ||
                npc.type == NPCID.DukeFishron ||
                npc.type == NPCID.HallowBoss ||
                npc.type == NPCID.CultistBoss ||
                NPC.downedPlantBoss)
            {
                minimum = 20;
                maximum = 30;
                return;
            }

            // Mechanical bosses.
            if (npc.type == NPCID.TheDestroyer ||
                npc.type == NPCID.Retinazer ||
                npc.type == NPCID.Spazmatism ||
                npc.type == NPCID.SkeletronPrime)
            {
                minimum = 15;
                maximum = 20;
                return;
            }

            // Queen Slime and early Hardmode bosses.
            if (Main.hardMode)
            {
                minimum = 10;
                maximum = 15;
                return;
            }

            // Skeletron and Dungeon Guardian.
            if (npc.type == NPCID.SkeletronHead ||
                npc.type == NPCID.DungeonGuardian)
            {
                minimum = 10;
                maximum = 15;
                return;
            }

            // Early pre-Hardmode bosses.
            minimum = 5;
            maximum = 10;
        }


        // ============================================================
        // WORLD-SPECIFIC ORE ITEM
        // ============================================================

        public static int GetOreItem(int tier)
        {
            switch (tier)
            {
                // ----------------------------------------------------
                // COPPER / TIN
                // ----------------------------------------------------

                case CopperTier:
                    return WorldGen.SavedOreTiers.Copper == TileID.Tin
                        ? ItemID.TinOre
                        : ItemID.CopperOre;

                // ----------------------------------------------------
                // IRON / LEAD
                // ----------------------------------------------------

                case IronTier:
                    return WorldGen.SavedOreTiers.Iron == TileID.Lead
                        ? ItemID.LeadOre
                        : ItemID.IronOre;

                // ----------------------------------------------------
                // SILVER / TUNGSTEN
                // ----------------------------------------------------

                case SilverTier:
                    return WorldGen.SavedOreTiers.Silver == TileID.Tungsten
                        ? ItemID.TungstenOre
                        : ItemID.SilverOre;

                // ----------------------------------------------------
                // GOLD / PLATINUM
                // ----------------------------------------------------

                case GoldTier:
                    return WorldGen.SavedOreTiers.Gold == TileID.Platinum
                        ? ItemID.PlatinumOre
                        : ItemID.GoldOre;

                // ----------------------------------------------------
                // DEMONITE / CRIMTANE
                // ----------------------------------------------------

                case EvilOreTier:
                    return WorldGen.crimson
                        ? ItemID.CrimtaneOre
                        : ItemID.DemoniteOre;

                // ----------------------------------------------------
                // HELLSTONE
                // ----------------------------------------------------

                case HellstoneTier:
                    return ItemID.Hellstone;

                // ----------------------------------------------------
                // COBALT / PALLADIUM
                // ----------------------------------------------------

                case CobaltTier:
                    return WorldGen.SavedOreTiers.Cobalt == TileID.Palladium
                        ? ItemID.PalladiumOre
                        : ItemID.CobaltOre;

                // ----------------------------------------------------
                // MYTHRIL / ORICHALCUM
                // ----------------------------------------------------

                case MythrilTier:
                    return WorldGen.SavedOreTiers.Mythril == TileID.Orichalcum
                        ? ItemID.OrichalcumOre
                        : ItemID.MythrilOre;

                // ----------------------------------------------------
                // ADAMANTITE / TITANIUM
                // ----------------------------------------------------

                case AdamantiteTier:
                    return WorldGen.SavedOreTiers.Adamantite == TileID.Titanium
                        ? ItemID.TitaniumOre
                        : ItemID.AdamantiteOre;

                // ----------------------------------------------------
                // CHLOROPHYTE
                // ----------------------------------------------------

                case ChlorophyteTier:
                    return ItemID.ChlorophyteOre;

                // ----------------------------------------------------
                // LUMINITE
                // ----------------------------------------------------

                case LuminiteTier:
                    return ItemID.LunarOre;
            }

            return ItemID.None;
        }


        // ============================================================
        // WORLD-SPECIFIC BAR ITEM
        // ============================================================

        public static int GetBarItem(int tier)
        {
            switch (tier)
            {
                case CopperTier:
                    return WorldGen.SavedOreTiers.Copper == TileID.Tin
                        ? ItemID.TinBar
                        : ItemID.CopperBar;

                case IronTier:
                    return WorldGen.SavedOreTiers.Iron == TileID.Lead
                        ? ItemID.LeadBar
                        : ItemID.IronBar;

                case SilverTier:
                    return WorldGen.SavedOreTiers.Silver == TileID.Tungsten
                        ? ItemID.TungstenBar
                        : ItemID.SilverBar;

                case GoldTier:
                    return WorldGen.SavedOreTiers.Gold == TileID.Platinum
                        ? ItemID.PlatinumBar
                        : ItemID.GoldBar;

                case EvilOreTier:
                    return WorldGen.crimson
                        ? ItemID.CrimtaneBar
                        : ItemID.DemoniteBar;

                case HellstoneTier:
                    return ItemID.HellstoneBar;

                case CobaltTier:
                    return WorldGen.SavedOreTiers.Cobalt == TileID.Palladium
                        ? ItemID.PalladiumBar
                        : ItemID.CobaltBar;

                case MythrilTier:
                    return WorldGen.SavedOreTiers.Mythril == TileID.Orichalcum
                        ? ItemID.OrichalcumBar
                        : ItemID.MythrilBar;

                case AdamantiteTier:
                    return WorldGen.SavedOreTiers.Adamantite == TileID.Titanium
                        ? ItemID.TitaniumBar
                        : ItemID.AdamantiteBar;

                case ChlorophyteTier:
                    return ItemID.ChlorophyteBar;

                case LuminiteTier:
                    return ItemID.LunarBar;
            }

            return ItemID.None;
        }


        // ============================================================
        // BOSS IDENTIFICATION
        // ============================================================

        public static bool IsBossNPC(NPC npc)
        {
            if (npc.boss)
                return true;

            if (npc.type >= 0 &&
                npc.type < NPCID.Sets.ShouldBeCountedAsBoss.Length)
            {
                return NPCID.Sets.ShouldBeCountedAsBoss[npc.type];
            }

            return false;
        }


        // ============================================================
        // BOSS PARTS AND MINIONS
        // ============================================================

        public static bool IsBossPart(int npcType)
        {
            switch (npcType)
            {
                // Eater of Worlds segments.
                case NPCID.EaterofWorldsBody:
                case NPCID.EaterofWorldsTail:

                // Destroyer segments.
                case NPCID.TheDestroyerBody:
                case NPCID.TheDestroyerTail:

                // Skeletron appendages.
                case NPCID.SkeletronHand:

                // Wall of Flesh appendages.
                case NPCID.WallofFleshEye:
                case NPCID.TheHungry:
                case NPCID.TheHungryII:

                // Brain of Cthulhu creepers.
                case NPCID.Creeper:

                // Plantera appendages.
                case NPCID.PlanterasHook:
                case NPCID.PlanterasTentacle:

                // Golem appendages.
                case NPCID.GolemFistLeft:
                case NPCID.GolemFistRight:
                case NPCID.GolemHead:
                case NPCID.GolemHeadFree:

                // Queen Slime minions.
                case NPCID.QueenSlimeMinionBlue:
                case NPCID.QueenSlimeMinionPink:
                case NPCID.QueenSlimeMinionPurple:

                // Moon Lord appendages.
                case NPCID.MoonLordHead:
                case NPCID.MoonLordHand:
                case NPCID.MoonLordFreeEye:
                case NPCID.MoonLordLeechBlob:
                    return true;
            }

            return false;
        }


        // ============================================================
        // LUNAR PILLAR IDENTIFICATION
        // ============================================================

        public static bool IsLunarPillarStructure(int npcType)
        {
            return npcType == NPCID.LunarTowerSolar ||
                   npcType == NPCID.LunarTowerVortex ||
                   npcType == NPCID.LunarTowerNebula ||
                   npcType == NPCID.LunarTowerStardust;
        }


        /// <summary>
        /// Returns the matching Lunar Fragment for a Pillar enemy.
        ///
        /// Stardust: NPC types 402-411.
        /// Solar: NPC types 412-419.
        /// Nebula: NPC types 420, 421, 423, and 424.
        /// Vortex: NPC types 425-429.
        ///
        /// 422 is the Vortex Tower itself, not a Nebula enemy.
        /// 518 is the Solar Spearman.
        /// </summary>
        public static bool TryGetLunarPillarFragment(
            int npcType,
            out int fragmentType)
        {
            fragmentType = ItemID.None;

            // Stardust enemies.
            if (npcType >= 402 && npcType <= 411)
            {
                fragmentType = ItemID.FragmentStardust;
                return true;
            }

            // Solar enemies.
            if ((npcType >= 412 && npcType <= 419) ||
                npcType == 518)
            {
                fragmentType = ItemID.FragmentSolar;
                return true;
            }

            // Nebula enemies.
            if (npcType == 420 ||
                npcType == 421 ||
                npcType == 423 ||
                npcType == 424)
            {
                fragmentType = ItemID.FragmentNebula;
                return true;
            }

            // Vortex enemies.
            if (npcType >= 425 && npcType <= 429)
            {
                fragmentType = ItemID.FragmentVortex;
                return true;
            }

            return false;
        }
    }
}