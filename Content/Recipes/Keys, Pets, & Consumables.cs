using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds vanilla-material recipes for keys, pet and mount items,
    /// consumables, event items, and traps.
    /// Existing vanilla recipes are left alone unless additional recipes
    /// are explicitly allowed.
    /// </summary>
    public class KeysPetsConsumables : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // DUNGEON KEYS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.GoldenKey, TileID.Anvils,
                (ItemID.GoldBar, 5),
                (ItemID.Bone, 10),
                (ItemID.Chain, 3));

            RecipeHelper.Add(ItemID.ShadowKey, TileID.Anvils,
                (ItemID.GoldenKey, 1),
                (ItemID.HellstoneBar, 10),
                (ItemID.Obsidian, 25),
                (ItemID.Bone, 50));

            // Plantera's Temple Key.
            RecipeHelper.Add(ItemID.TempleKey, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 12),
                (ItemID.JungleSpores, 35),
                (ItemID.LifeFruit, 2),
                (ItemID.SoulofSight, 5));

            // Biome keys.
            RecipeHelper.Add(ItemID.CorruptionKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.DemoniteBar, 15),
                (ItemID.ShadowScale, 15),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            RecipeHelper.Add(ItemID.CrimsonKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.CrimtaneBar, 15),
                (ItemID.TissueSample, 15),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            RecipeHelper.Add(ItemID.HallowedKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.HallowedBar, 20),
                (ItemID.PixieDust, 25),
                (ItemID.UnicornHorn, 5),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            RecipeHelper.Add(ItemID.JungleKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.JungleSpores, 50),
                (ItemID.Stinger, 20),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            RecipeHelper.Add(ItemID.FrozenKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.IceBlock, 100),
                (ItemID.FrostCore, 2),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            // Desert Key.
            RecipeHelper.Add(ItemID.DungeonDesertKey, TileID.MythrilAnvil,
                (ItemID.TempleKey, 1),
                (ItemID.DesertFossil, 50),
                (ItemID.AntlionMandible, 15),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            // ------------------------------------------------------------
            // PETS AND MOUNT SUMMON ITEMS
            // ------------------------------------------------------------

            // The Angler's Bunny mount is an early-game utility reward.
            RecipeHelper.Add(ItemID.FuzzyCarrot, TileID.Anvils,
                (ItemID.BunnyCage, 1),
                (ItemID.Hay, 25),
                (ItemID.GrassSeeds, 20),
                (ItemID.GoldBar, 8));

            // Mounts are gated behind the boss or event that normally drops them.
            AddGatedRecipe(ItemID.SlimySaddle, TileID.Anvils,
                "AfterKingSlime", "After defeating King Slime", () => NPC.downedSlimeKing,
                (ItemID.Gel, 100), (ItemID.PinkGel, 10), (ItemID.GoldBar, 10));

            AddGatedRecipe(ItemID.HoneyedGoggles, TileID.Anvils,
                "AfterQueenBee", "After defeating Queen Bee", () => NPC.downedQueenBee,
                (ItemID.BeeWax, 25), (ItemID.Stinger, 15), (ItemID.HoneyBlock, 50),
                (ItemID.Silk, 10));

            AddGatedRecipe(ItemID.HardySaddle, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.TurtleShell, 2), (ItemID.ChlorophyteBar, 10),
                (ItemID.Coral, 30), (ItemID.MythrilBar, 15));

            AddGatedRecipe(ItemID.BlessedApple, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.UnicornHorn, 10), (ItemID.PixieDust, 25),
                (ItemID.HallowedBar, 12), (ItemID.SoulofLight, 10));

            AddGatedRecipe(ItemID.SuperheatedBlood, TileID.MythrilAnvil,
                "AfterWallOfFlesh", "After defeating the Wall of Flesh", () => Main.hardMode,
                (ItemID.HellstoneBar, 20), (ItemID.Obsidian, 50),
                (ItemID.LavaBucket, 1), (ItemID.MagmaStone, 1));

            AddGatedRecipe(ItemID.ScalyTruffle, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.SnowBlock, 100), (ItemID.IceBlock, 100),
                (ItemID.SoulofLight, 10), (ItemID.SoulofNight, 10),
                (ItemID.SharkFin, 10));

            AddGatedRecipe(ItemID.DarkMageBookMountItem, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.Book, 10), (ItemID.Silk, 30), (ItemID.ManaCrystal, 3),
                (ItemID.Bone, 30), (ItemID.DefenderMedal, 10));

            AddGatedRecipe(ItemID.QueenSlimeMountSaddle, TileID.MythrilAnvil,
                "AfterQueenSlime", "After defeating Queen Slime", () => NPC.downedQueenSlime,
                (ItemID.Gel, 100), (ItemID.CrystalShard, 30),
                (ItemID.HallowedBar, 15), (ItemID.SoulofLight, 10));

            AddGatedRecipe(ItemID.ReindeerBells, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.SoulofFlight, 20), (ItemID.Ectoplasm, 15),
                (ItemID.IceBlock, 100), (ItemID.FallenStar, 15), (ItemID.GoldBar, 20));

            AddGatedRecipe(ItemID.PirateShipMountItem, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.PirateMap, 1), (ItemID.Sail, 2), (ItemID.GoldBar, 30),
                (ItemID.Ectoplasm, 20), (ItemID.SoulofMight, 15));

            AddGatedRecipe(ItemID.SpookyWoodMountItem, TileID.MythrilAnvil,
                "AfterMourningWood", "After defeating Mourning Wood", () => NPC.downedHalloweenTree,
                (ItemID.SpookyWood, 150), (ItemID.SpookyTwig, 1),
                (ItemID.Ectoplasm, 20), (ItemID.SoulofFright, 15));

            AddGatedRecipe(ItemID.SantankMountItem, TileID.MythrilAnvil,
                "AfterSantaNK1", "After defeating Santa-NK1", () => NPC.downedChristmasSantank,
                (ItemID.CandyCaneBlock, 150), (ItemID.Present, 20),
                (ItemID.Ectoplasm, 20), (ItemID.HallowedBar, 15));

            AddGatedRecipe(ItemID.WitchBroom, TileID.MythrilAnvil,
                "AfterMourningWood", "After defeating Mourning Wood", () => NPC.downedHalloweenTree,
                (ItemID.SpookyWood, 150), (ItemID.Ectoplasm, 25),
                (ItemID.SoulofFright, 15), (ItemID.Pumpkin, 50));

            AddGatedRecipe(ItemID.WallOfFleshGoatMountItem, TileID.MythrilAnvil,
                "AfterWallOfFlesh", "After defeating the Wall of Flesh", () => Main.hardMode,
                (ItemID.HellstoneBar, 20), (ItemID.Obsidian, 50),
                (ItemID.SoulofNight, 15), (ItemID.GoldBar, 15));

            AddGatedRecipe(ItemID.PogoStick, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.IronBar, 20), (ItemID.Silk, 20),
                (ItemID.Gel, 50), (ItemID.FallenStar, 10));

            AddGatedRecipe(ItemID.GolfCart, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.IronBar, 20), (ItemID.Wire, 25),
                (ItemID.Glass, 10), (ItemID.GolfBall, 10));

            AddGatedRecipe(ItemID.MolluskWhistle, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.Seashell, 15), (ItemID.Coral, 20),
                (ItemID.Silk, 15), (ItemID.GoldBar, 10));

            AddGatedRecipe(ItemID.PaintedHorseSaddle, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.Leather, 20), (ItemID.Silk, 15),
                (ItemID.Wood, 30), (ItemID.GoldBar, 10));

            AddGatedRecipe(ItemID.MajesticHorseSaddle, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.Leather, 25), (ItemID.Silk, 20),
                (ItemID.HallowedBar, 10), (ItemID.GoldBar, 15));

            AddGatedRecipe(ItemID.DarkHorseSaddle, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.Leather, 25), (ItemID.Silk, 20),
                (ItemID.HellstoneBar, 15), (ItemID.SoulofNight, 10));

            AddGatedRecipe(ItemID.WolfMountItem, TileID.MythrilAnvil,
                "AfterWallOfFlesh", "After defeating the Wall of Flesh", () => Main.hardMode,
                (ItemID.Bone, 40), (ItemID.Silk, 25),
                (ItemID.SoulofNight, 15), (ItemID.GoldBar, 15));

            AddGatedRecipe(ItemID.AncientHorn, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.DesertFossil, 100), (ItemID.AntlionMandible, 20),
                (ItemID.Bone, 50), (ItemID.SoulofMight, 10));

            AddGatedRecipe(ItemID.BrainScrambler, TileID.MythrilAnvil,
                "AfterGolem", "After defeating Golem", () => NPC.downedGolemBoss,
                (ItemID.MartianConduitPlating, 100), (ItemID.Wire, 50),
                (ItemID.HallowedBar, 20), (ItemID.Lens, 10));

            AddGatedRecipe(ItemID.CosmicCarKey, TileID.MythrilAnvil,
                "AfterMartianMadness", "After clearing the Martian Madness event", () => NPC.downedMartians,
                (ItemID.MartianConduitPlating, 150), (ItemID.SoulofFlight, 25),
                (ItemID.FallenStar, 30), (ItemID.Wire, 50));

            AddGatedRecipe(ItemID.ShrimpyTruffle, TileID.MythrilAnvil,
                "AfterDukeFishron", "After defeating Duke Fishron", () => NPC.downedFishron,
                (ItemID.TruffleWorm, 1), (ItemID.SharkFin, 25),
                (ItemID.Coral, 50), (ItemID.SoulofFlight, 25));

            // Additional non-Master-Mode pets. These are commonly obtained
            // from rare drops, chests, NPCs, or biome-specific sources.
            AddGatedRecipe(ItemID.AmberMosquito, TileID.Anvils,
                "AfterEyeOfCthulhu", "After defeating the Eye of Cthulhu", () => NPC.downedBoss1,
                (ItemID.Amber, 3), (ItemID.DesertFossil, 40),
                (ItemID.Glass, 10), (ItemID.GoldBar, 5));

            AddGatedRecipe(ItemID.EatersBone, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.RottenChunk, 30), (ItemID.ShadowScale, 10),
                (ItemID.DemoniteBar, 8), (ItemID.Bone, 20));

            AddGatedRecipe(ItemID.BoneRattle, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.Vertebrae, 30), (ItemID.TissueSample, 10),
                (ItemID.CrimtaneBar, 8), (ItemID.Bone, 20));

            AddGatedRecipe(ItemID.Nectar, TileID.Anvils,
                "AfterQueenBee", "After defeating Queen Bee", () => NPC.downedQueenBee,
                (ItemID.BeeWax, 25), (ItemID.HoneyBlock, 30),
                (ItemID.Stinger, 10), (ItemID.JungleSpores, 10));

            AddGatedRecipe(ItemID.BambooLeaf, TileID.Anvils,
                "AfterQueenBee", "After defeating Queen Bee", () => NPC.downedQueenBee,
                (ItemID.BambooBlock, 50), (ItemID.JungleSpores, 20),
                (ItemID.Silk, 10), (ItemID.GoldBar, 5));

            AddGatedRecipe(ItemID.BoneKey, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.Bone, 300), (ItemID.GoldBar, 25),
                (ItemID.SoulofNight, 10), (ItemID.Ectoplasm, 10));

            AddGatedRecipe(ItemID.BabyGrinchMischiefWhistle, TileID.MythrilAnvil,
                "AfterIceQueen", "After defeating the Ice Queen", () => NPC.downedChristmasIceQueen,
                (ItemID.SnowBlock, 100), (ItemID.IceBlock, 100),
                (ItemID.FrostCore, 2), (ItemID.Ectoplasm, 15));

            AddGatedRecipe(ItemID.ToySled, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.IceBlock, 150), (ItemID.FrostCore, 2),
                (ItemID.SoulofLight, 10), (ItemID.HallowedBar, 8));

            AddGatedRecipe(ItemID.StrangeGlowingMushroom, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.GlowingMushroom, 100), (ItemID.MushroomGrassSeeds, 10),
                (ItemID.Ectoplasm, 10), (ItemID.GoldBar, 10));

            AddGatedRecipe(ItemID.Seedling, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.ChlorophyteBar, 15), (ItemID.JungleSpores, 50),
                (ItemID.Vine, 20), (ItemID.LifeFruit, 2));

            AddGatedRecipe(ItemID.SpiderEgg, TileID.MythrilAnvil,
                "AfterPumpking", "After defeating Pumpking", () => NPC.downedHalloweenKing,
                (ItemID.SpiderFang, 25), (ItemID.SpookyWood, 100),
                (ItemID.Ectoplasm, 15), (ItemID.SoulofFright, 10));

            AddGatedRecipe(ItemID.TikiTotem, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.JungleSpores, 50), (ItemID.RichMahogany, 100),
                (ItemID.Vine, 15), (ItemID.LihzahrdBrick, 25));

            AddGatedRecipe(ItemID.Seaweed, TileID.Anvils,
                "AfterQueenBee", "After defeating Queen Bee", () => NPC.downedQueenBee,
                (ItemID.Coral, 25), (ItemID.Seashell, 15),
                (ItemID.JungleSpores, 20), (ItemID.GoldBar, 5));

            AddGatedRecipe(ItemID.FullMoonSqueakyToy, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.Leather, 20), (ItemID.Silk, 20),
                (ItemID.MoonStone, 1), (ItemID.Ectoplasm, 10));

            AddGatedRecipe(ItemID.GlommerPetItem, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.GlowingMushroom, 50), (ItemID.FallenStar, 10),
                (ItemID.Ectoplasm, 10), (ItemID.SoulofLight, 10));

            AddGatedRecipe(ItemID.SpiffoPlush, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.Silk, 30), (ItemID.Leather, 10),
                (ItemID.GoldBar, 10), (ItemID.Bone, 20));

            // The two evil-biome light pets are alternate recipes for the
            // corresponding world-orb items, and still require the evil boss.
            AddGatedRecipe(ItemID.ShadowOrb, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.ShadowScale, 10), (ItemID.DemoniteBar, 8),
                (ItemID.GlowingMushroom, 20), (ItemID.FallenStar, 5));

            AddGatedRecipe(ItemID.CrimsonHeart, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.TissueSample, 10), (ItemID.CrimtaneBar, 8),
                (ItemID.GlowingMushroom, 20), (ItemID.FallenStar, 5));

            // Boss pets, including the Master Mode pet drops, can be crafted
            // only after their source boss has been defeated.
            AddGatedRecipe(ItemID.KingSlimePetItem, TileID.Anvils,
                "AfterKingSlime", "After defeating King Slime", () => NPC.downedSlimeKing,
                (ItemID.Gel, 100), (ItemID.PinkGel, 15),
                (ItemID.GoldBar, 10), (ItemID.SlimeCrown, 1));

            AddGatedRecipe(ItemID.EyeOfCthulhuPetItem, TileID.Anvils,
                "AfterEyeOfCthulhu", "After defeating the Eye of Cthulhu", () => NPC.downedBoss1,
                (ItemID.Lens, 20), (ItemID.DemoniteBar, 10),
                (ItemID.GoldBar, 10), (ItemID.FallenStar, 10));

            AddGatedRecipe(ItemID.EaterOfWorldsPetItem, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.RottenChunk, 30), (ItemID.ShadowScale, 15),
                (ItemID.DemoniteBar, 10), (ItemID.VilePowder, 20));

            AddGatedRecipe(ItemID.BrainOfCthulhuPetItem, TileID.Anvils,
                "AfterEvilBoss", "After defeating the Eater of Worlds or Brain of Cthulhu", () => NPC.downedBoss2,
                (ItemID.Vertebrae, 30), (ItemID.TissueSample, 15),
                (ItemID.CrimtaneBar, 10), (ItemID.ViciousPowder, 20));

            AddGatedRecipe(ItemID.SkeletronPetItem, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.Bone, 100), (ItemID.Book, 5),
                (ItemID.GoldBar, 15), (ItemID.SoulofNight, 5));

            AddGatedRecipe(ItemID.QueenBeePetItem, TileID.Anvils,
                "AfterQueenBee", "After defeating Queen Bee", () => NPC.downedQueenBee,
                (ItemID.BeeWax, 40), (ItemID.HoneyBlock, 50),
                (ItemID.Stinger, 20), (ItemID.JungleSpores, 15));

            AddGatedRecipe(ItemID.QueenSlimePetItem, TileID.MythrilAnvil,
                "AfterQueenSlime", "After defeating Queen Slime", () => NPC.downedQueenSlime,
                (ItemID.Gel, 100), (ItemID.PinkGel, 25),
                (ItemID.CrystalShard, 30), (ItemID.HallowedBar, 10));

            AddGatedRecipe(ItemID.DestroyerPetItem, TileID.MythrilAnvil,
                "AfterDestroyer", "After defeating the Destroyer", () => NPC.downedMechBoss1,
                (ItemID.SoulofMight, 25), (ItemID.HallowedBar, 20),
                (ItemID.Wire, 30), (ItemID.SoulofFlight, 10));

            AddGatedRecipe(ItemID.TwinsPetItem, TileID.MythrilAnvil,
                "AfterTwins", "After defeating the Twins", () => NPC.downedMechBoss2,
                (ItemID.SoulofSight, 25), (ItemID.HallowedBar, 20),
                (ItemID.Lens, 20), (ItemID.SoulofLight, 10));

            AddGatedRecipe(ItemID.SkeletronPrimePetItem, TileID.MythrilAnvil,
                "AfterSkeletronPrime", "After defeating Skeletron Prime", () => NPC.downedMechBoss3,
                (ItemID.SoulofFright, 25), (ItemID.HallowedBar, 20),
                (ItemID.Bone, 50), (ItemID.SoulofNight, 10));

            AddGatedRecipe(ItemID.PlanteraPetItem, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.ChlorophyteBar, 20), (ItemID.JungleSpores, 50),
                (ItemID.Seed, 30), (ItemID.LifeFruit, 3));

            AddGatedRecipe(ItemID.GolemPetItem, TileID.MythrilAnvil,
                "AfterGolem", "After defeating Golem", () => NPC.downedGolemBoss,
                (ItemID.LihzahrdBrick, 100), (ItemID.BeetleHusk, 20),
                (ItemID.LihzahrdPowerCell, 1), (ItemID.ChlorophyteBar, 15));

            AddGatedRecipe(ItemID.DukeFishronPetItem, TileID.MythrilAnvil,
                "AfterDukeFishron", "After defeating Duke Fishron", () => NPC.downedFishron,
                (ItemID.TruffleWorm, 1), (ItemID.SharkFin, 20),
                (ItemID.SoulofFlight, 20), (ItemID.Coral, 30));

            AddGatedRecipe(ItemID.LunaticCultistPetItem, TileID.LunarCraftingStation,
                "AfterLunaticCultist", "After defeating the Lunatic Cultist", () => NPC.downedAncientCultist,
                (ItemID.Ectoplasm, 25), (ItemID.FragmentSolar, 10),
                (ItemID.FragmentVortex, 10), (ItemID.FragmentNebula, 10),
                (ItemID.FragmentStardust, 10));

            AddGatedRecipe(ItemID.MoonLordPetItem, TileID.LunarCraftingStation,
                "AfterMoonLord", "After defeating Moon Lord", () => NPC.downedMoonlord,
                (ItemID.LunarBar, 20), (ItemID.FragmentSolar, 15),
                (ItemID.FragmentVortex, 15), (ItemID.FragmentNebula, 15),
                (ItemID.FragmentStardust, 15));

            AddGatedRecipe(ItemID.FairyQueenPetItem, TileID.LunarCraftingStation,
                "AfterEmpressOfLight", "After defeating the Empress of Light", () => NPC.downedEmpressOfLight,
                (ItemID.PixieDust, 50), (ItemID.CrystalShard, 50),
                (ItemID.HallowedBar, 20), (ItemID.UnicornHorn, 10));

            AddGatedRecipe(ItemID.PumpkingPetItem, TileID.MythrilAnvil,
                "AfterPumpking", "After defeating Pumpking", () => NPC.downedHalloweenKing,
                (ItemID.SpookyWood, 100), (ItemID.Ectoplasm, 20),
                (ItemID.Pumpkin, 50), (ItemID.SoulofFright, 15));

            AddGatedRecipe(ItemID.EverscreamPetItem, TileID.MythrilAnvil,
                "AfterEverscream", "After defeating Everscream", () => NPC.downedChristmasTree,
                (ItemID.SnowBlock, 100), (ItemID.IceBlock, 100),
                (ItemID.Ectoplasm, 20), (ItemID.SoulofFlight, 20));

            AddGatedRecipe(ItemID.IceQueenPetItem, TileID.MythrilAnvil,
                "AfterIceQueen", "After defeating the Ice Queen", () => NPC.downedChristmasIceQueen,
                (ItemID.IceBlock, 150), (ItemID.FrostCore, 3),
                (ItemID.Ectoplasm, 25), (ItemID.SoulofFlight, 20));

            AddGatedRecipe(ItemID.MartianPetItem, TileID.MythrilAnvil,
                "AfterMartianMadness", "After clearing the Martian Madness event", () => NPC.downedMartians,
                (ItemID.MartianConduitPlating, 100), (ItemID.FallenStar, 25),
                (ItemID.SoulofFlight, 20), (ItemID.Wire, 50));

            AddGatedRecipe(ItemID.DD2OgrePetItem, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.DefenderMedal, 30), (ItemID.DD2EnergyCrystal, 100),
                (ItemID.HallowedBar, 20), (ItemID.SoulofMight, 10));

            AddGatedRecipe(ItemID.DD2BetsyPetItem, TileID.MythrilAnvil,
                "AfterGolem", "After defeating Golem", () => NPC.downedGolemBoss,
                (ItemID.DefenderMedal, 50), (ItemID.DD2EnergyCrystal, 150),
                (ItemID.ChlorophyteBar, 25), (ItemID.Ectoplasm, 20));

            // Light pets are included as well. Fairy Bell is intentionally
            // omitted here because vanilla already provides its recipe.
            AddGatedRecipe(ItemID.MagicLantern, TileID.Anvils,
                "AfterSkeletron", "After defeating Skeletron", () => NPC.downedBoss3,
                (ItemID.GoldBar, 10), (ItemID.Glass, 15),
                (ItemID.FallenStar, 10), (ItemID.Bone, 20));

            AddGatedRecipe(ItemID.WispinaBottle, TileID.MythrilAnvil,
                "AfterPlantera", "After defeating Plantera", () => NPC.downedPlantBoss,
                (ItemID.Ectoplasm, 20), (ItemID.Bone, 50),
                (ItemID.SoulofLight, 15), (ItemID.Glass, 20));

            AddGatedRecipe(ItemID.DD2PetGhost, TileID.MythrilAnvil,
                "AfterMechanicalBoss", "After defeating a Mechanical Boss", () => NPC.downedMechBossAny,
                (ItemID.DefenderMedal, 25), (ItemID.Ectoplasm, 15),
                (ItemID.SoulofNight, 15), (ItemID.HallowedBar, 10));
            AddGatedRecipe(ItemID.SuspiciousLookingTentacle, TileID.LunarCraftingStation,
                "AfterMoonLord", "After defeating Moon Lord", () => NPC.downedMoonlord,
                (ItemID.LunarBar, 15), (ItemID.FragmentSolar, 10),
                (ItemID.FragmentVortex, 10), (ItemID.FragmentNebula, 10),
                (ItemID.FragmentStardust, 10));

            // Companion Cube is a pre-Hardmode pet, so keep its recipe
            // affordable and available early. It uses no Luminite, preventing
            // the Traveling Merchant shimmer-decraft exploit.
            RecipeHelper.Add(ItemID.CompanionCube, TileID.Anvils,
                (ItemID.GoldBar, 15), (ItemID.Glass, 20), (ItemID.Wire, 10));

            // Piggy Bank + money + feathers creates the portable storage item.
            RecipeHelper.Add(ItemID.MoneyTrough, TileID.TinkerersWorkbench, true,
                (ItemID.PiggyBank, 1),
                (ItemID.GoldCoin, 10),
                (ItemID.Feather, 10));

            // ------------------------------------------------------------
            // CONSUMABLES AND EVENT ITEMS
            // ------------------------------------------------------------

            // Blood Moon summoning item.
            RecipeHelper.Add(ItemID.BloodMoonStarter, TileID.Anvils,
                (ItemID.Lens, 5),
                (ItemID.Bone, 20),
                (ItemID.GoldBar, 8),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.LihzahrdPowerCell, TileID.MythrilAnvil,
                (ItemID.SolarTablet, 1),
                (ItemID.LihzahrdBrick, 15),
                (ItemID.ChlorophyteBar, 5));

            RecipeHelper.Add(ItemID.WhoopieCushion, TileID.WorkBenches,
                (ItemID.Gel, 25),
                (ItemID.Silk, 5),
                (ItemID.Bone, 10),
                (ItemID.IronBar, 5));

            RecipeHelper.Add(ItemID.SnowGlobe, TileID.WorkBenches, true,
                (ItemID.SnowBlock, 50),
                (ItemID.IceBlock, 20),
                (ItemID.Glass, 10),
                (ItemID.HallowedBar, 5));

            RecipeHelper.Add(ItemID.GoldenDelight, TileID.CookingPots, true,
                (ItemID.GoldenCarp, 1));

            // ------------------------------------------------------------
            // TRAPS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.DartTrap, TileID.HeavyWorkBench,
                (ItemID.IronBar, 10),
                (ItemID.Wire, 10),
                (ItemID.StoneBlock, 50),
                (ItemID.PoisonDart, 10));

            RecipeHelper.Add(ItemID.SuperDartTrap, TileID.HeavyWorkBench,
                (ItemID.DartTrap, 1),
                (ItemID.ChlorophyteBar, 8),
                (ItemID.LihzahrdBrick, 20),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.SpearTrap, TileID.HeavyWorkBench,
                (ItemID.Spear, 3),
                (ItemID.LihzahrdBrick, 25),
                (ItemID.IronBar, 10),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.SpikyBallTrap, TileID.HeavyWorkBench,
                (ItemID.SpikyBall, 25),
                (ItemID.LihzahrdBrick, 20),
                (ItemID.IronBar, 10),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.FlameTrap, TileID.HeavyWorkBench,
                (ItemID.HellstoneBar, 15),
                (ItemID.Fireblossom, 5),
                (ItemID.LihzahrdBrick, 20),
                (ItemID.Wire, 15));

            RecipeHelper.Add(ItemID.GeyserTrap, TileID.Anvils,
                (ItemID.StoneBlock, 50),
                (ItemID.HellstoneBar, 10),
                (ItemID.LavaBucket, 1),
                (ItemID.Wire, 10));
        }

        private static void AddGatedRecipe(
            int resultType,
            int station,
            string conditionKey,
            string conditionDescription,
            Func<bool> condition,
            params (int itemType, int stack)[] ingredients)
        {
            // Do not replace or duplicate recipes already supplied by vanilla
            // or another loaded mod.
            if (resultType <= ItemID.None || HasRecipe(resultType))
                return;

            foreach (var ingredient in ingredients)
            {
                if (ingredient.itemType <= ItemID.None || ingredient.stack <= 0)
                    return;
            }

            Recipe recipe = Recipe.Create(resultType);

            foreach (var ingredient in ingredients)
                recipe.AddIngredient(ingredient.itemType, ingredient.stack);

            if (station >= 0)
                recipe.AddTile(station);

            LocalizedText requirement = Language.GetOrRegister(
                "Mods.CraftEverything.Conditions." + conditionKey,
                () => conditionDescription);

            recipe.AddCondition(requirement, condition);
            recipe.AddDecraftCondition(requirement, condition);
            recipe.Register();
        }

        private static bool HasRecipe(int itemType)
        {
            if (Main.recipe == null)
                return false;

            for (int i = 0; i < Recipe.numRecipes && i < Main.recipe.Length; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe != null && recipe.createItem != null &&
                    recipe.createItem.type == itemType)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
