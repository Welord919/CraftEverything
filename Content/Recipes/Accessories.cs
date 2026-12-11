using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds crafting recipes for vanilla Terraria accessories.
    /// All recipes use the shared RecipeHelper.
    /// </summary>
    public class Accessories : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // MOVEMENT, JUMPING, AND MOBILITY
            // ------------------------------------------------------------

            // ------------------------------------------------------------
            // BOTTLE AND JUMP ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.CloudinaBottle, TileID.WorkBenches,
                (ItemID.Cloud, 25),
                (ItemID.Bottle, 10),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.TsunamiInABottle, TileID.Anvils,
                (ItemID.Cloud, 25),
                (ItemID.WaterBucket, 1),
                (ItemID.FallenStar, 8));

            // ------------------------------------------------------------
            // BALLOONS AND FALL-DAMAGE PROTECTION
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.ShinyRedBalloon, TileID.WorkBenches,
                (ItemID.Cloud, 20),
                (ItemID.Silk, 8),
                (ItemID.RedDye, 1),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.LuckyHorseshoe, TileID.Anvils,
                (ItemID.GoldBar, 12),
                (ItemID.Cloud, 15),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.FlyingCarpet, TileID.Anvils,
                (ItemID.Silk, 20),
                (ItemID.Sandstone, 30),
                (ItemID.AntlionMandible, 5));

            // ------------------------------------------------------------
            // MOVEMENT SPEED AND BOOTS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.Aglet, TileID.WorkBenches,
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.AnkletoftheWind, TileID.Anvils,
                (ItemID.JungleSpores, 12),
                (ItemID.Vine, 7),
                (ItemID.GoldBar, 3));

            RecipeHelper.Add(ItemID.HermesBoots, TileID.WorkBenches,
                (ItemID.Silk, 10),
                (ItemID.FallenStar, 5),
                (ItemID.SwiftnessPotion, 2));

            RecipeHelper.Add(ItemID.FlurryBoots, TileID.Anvils,
                (ItemID.IceBlock, 30),
                (ItemID.Silk, 10),
                (ItemID.SwiftnessPotion, 2));

            // Dunerider Boots.
            RecipeHelper.Add(ItemID.SandBoots, TileID.Anvils,
                (ItemID.Sandstone, 40),
                (ItemID.AntlionMandible, 10),
                (ItemID.Silk, 5));

            // Sailfish Boots.
            RecipeHelper.Add(ItemID.SailfishBoots, TileID.Anvils,
                (ItemID.Coral, 10),
                (ItemID.SharkFin, 5),
                (ItemID.Seashell, 5),
                (ItemID.Silk, 10));

            // Flame Waker Boots.
            RecipeHelper.Add(ItemID.FlameWakerBoots, TileID.Anvils,
                (ItemID.Silk, 10),
                (ItemID.HellstoneBar, 10));

            // ------------------------------------------------------------
            // CLIMBING AND WALL MOVEMENT
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.ShoeSpikes, TileID.Anvils,
                (ItemID.IronBar, 10),
                (ItemID.Chain, 5));

            RecipeHelper.Add(ItemID.ClimbingClaws, TileID.Anvils,
                (ItemID.IronBar, 10),
                (ItemID.Silk, 5));

            // ------------------------------------------------------------
            // WATER AND SWIMMING ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.WaterWalkingBoots, TileID.Anvils,
                (ItemID.HermesBoots, 1),
                (ItemID.Coral, 10),
                (ItemID.SharkFin, 3),
                (ItemID.Obsidian, 15));

            RecipeHelper.Add(ItemID.Flipper, TileID.Anvils,
                (ItemID.Coral, 15),
                (ItemID.SharkFin, 3),
                (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.FrogLeg, TileID.Anvils,
                (ItemID.JungleSpores, 15),
                (ItemID.Vine, 5),
                (ItemID.Gel, 25));

            RecipeHelper.Add(ItemID.DivingHelmet, TileID.Anvils, true,
                (ItemID.SharkFin, 5),
                (ItemID.Coral, 10),
                (ItemID.IronBar, 8));

            // ------------------------------------------------------------
            // OTHER MOBILITY ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.IceSkates, TileID.Anvils,
                (ItemID.IceBlock, 35),
                (ItemID.Silk, 15));

            RecipeHelper.Add(ItemID.FlowerBoots, TileID.Anvils,
                (ItemID.JungleSpores, 25),
                (ItemID.Vine, 10),
                (ItemID.JungleGrassSeeds, 10));

            // Step Stool: vanilla item ID 4341.
            RecipeHelper.Add(4341, TileID.WorkBenches,
                (ItemID.Wood, 20),
                (ItemID.IronBar, 5));

            RecipeHelper.Add(ItemID.Umbrella, TileID.Loom, true,
                (ItemID.Silk, 10),
                (ItemID.Wood, 12),
                (ItemID.IronBar, 4));

            RecipeHelper.Add(ItemID.HandWarmer, TileID.Loom, true,
                (ItemID.Silk, 10),
                (ItemID.FlinxFur, 2));

            // ------------------------------------------------------------
            // WINGS AND FLIGHT ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.HarpyWings, TileID.Anvils,
                (ItemID.GiantHarpyFeather, 1),
                (ItemID.Feather, 40),
                (ItemID.SoulBottleFlight, 20));

            RecipeHelper.Add(ItemID.CreativeWings, TileID.Anvils,
                (ItemID.Feather, 15),
                (ItemID.Cloud, 40));

            RecipeHelper.Add(ItemID.FinWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.Coral, 15),
                (ItemID.SharkFin, 10),
                (ItemID.Seashell, 5));

            RecipeHelper.Add(ItemID.FishronWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.Coral, 20),
                (ItemID.SharkFin, 15),
                (ItemID.SoulofNight, 8));

            // ------------------------------------------------------------
            // POST-PLANTERA WINGS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.MothronWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.BrokenHeroSword, 1),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.RainbowWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.Ectoplasm, 10),
                (ItemID.PixieDust, 20),
                (ItemID.CrystalShard, 10));

            RecipeHelper.Add(ItemID.EmpressFlightBooster, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.EmpressButterfly, 1),
                (ItemID.Ectoplasm, 10),
                (ItemID.PixieDust, 15));

            RecipeHelper.Add(ItemID.FestiveWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.Ectoplasm, 10),
                (ItemID.SnowBlock, 50),
                (ItemID.Silk, 20));

            // ------------------------------------------------------------
            // POST-GOLEM WINGS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.BetsyWings, TileID.MythrilAnvil,
                (ItemID.SoulofFlight, 20),
                (ItemID.DefenderMedal, 25),
                (ItemID.Ectoplasm, 10),
                (ItemID.LihzahrdBrick, 30));

            // ------------------------------------------------------------
            // MOON LORD WINGS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.LongRainbowTrailWings, TileID.LunarCraftingStation,
                (ItemID.SoulofFlight, 20),
                (ItemID.LunarBar, 10),
                (ItemID.FragmentSolar, 10),
                (ItemID.FragmentVortex, 10),
                (ItemID.FragmentNebula, 10),
                (ItemID.FragmentStardust, 10));


            // ------------------------------------------------------------
            // COMBAT AND DEFENSIVE ACCESSORIES
            // ------------------------------------------------------------

            // ------------------------------------------------------------
            // REGENERATION, STAR, AND MANA ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.BandofRegeneration, TileID.Anvils,
                (ItemID.LifeCrystal, 1),
                (ItemID.Daybloom, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.BandofStarpower, TileID.Anvils,
                (ItemID.FallenStar, 10),
                (ItemID.Sapphire, 3),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.CelestialCuffs, TileID.Anvils,
                (ItemID.TreasureMagnet, 1),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.StarCloak, TileID.MythrilAnvil,
                (ItemID.FallenStar, 15),
                (ItemID.Silk, 10),
                (ItemID.HallowedBar, 8));

            RecipeHelper.Add(ItemID.CrossNecklace, TileID.Anvils,
                (ItemID.GoldBar, 15),
                (ItemID.Silk, 15),
                (ItemID.FallenStar, 10));

            RecipeHelper.Add(ItemID.ShinyStone, TileID.MythrilAnvil,
                (ItemID.CrystalShard, 20),
                (ItemID.HallowedBar, 12),
                (ItemID.Ectoplasm, 10));

            // ------------------------------------------------------------
            // SHIELDS AND KNOCKBACK DEFENSE
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.CobaltShield, TileID.Anvils,
                (ItemID.CobaltBar, 15),
                (ItemID.Obsidian, 20),
                (ItemID.Chain, 5));

            RecipeHelper.Add(ItemID.EoCShield, TileID.Anvils,
                (ItemID.DemoniteBar, 6),
                (ItemID.CrimtaneBar, 6),
                (ItemID.Lens, 5));

            RecipeHelper.Add(ItemID.PaladinsShield, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 25),
                (ItemID.TurtleShell, 3));

            RecipeHelper.Add(ItemID.FrozenTurtleShell, TileID.MythrilAnvil,
                (ItemID.TurtleShell, 1),
                (ItemID.FrostCore, 2),
                (ItemID.IceBlock, 50),
                (ItemID.HallowedBar, 8));

            RecipeHelper.Add(ItemID.Shackle, TileID.Anvils,
                (ItemID.Chain, 10),
                (ItemID.IronBar, 5));

            // ------------------------------------------------------------
            // LAVA AND OBSIDIAN ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.LavaCharm, TileID.Anvils,
                (ItemID.HellstoneBar, 20),
                (ItemID.Obsidian, 20),
                (ItemID.Fireblossom, 5));

            RecipeHelper.Add(ItemID.MagmaStone, TileID.Anvils,
                (ItemID.HellstoneBar, 15),
                (ItemID.Obsidian, 25),
                (ItemID.LavaBucket, 1));

            RecipeHelper.Add(ItemID.ObsidianRose, TileID.Anvils,
                (ItemID.Obsidian, 30),
                (ItemID.Fireblossom, 5),
                (ItemID.HellstoneBar, 4));

            // ------------------------------------------------------------
            // MELEE AND DAMAGE ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.TitanGlove, TileID.Anvils,
                (ItemID.Leather, 10),
                (ItemID.Bone, 30),
                (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.FeralClaws, TileID.Anvils,
                (ItemID.JungleSpores, 15),
                (ItemID.Stinger, 8),
                (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.BoneGlove, TileID.MythrilAnvil,
                (ItemID.Bone, 100),
                (ItemID.HellstoneBar, 10),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.SharkToothNecklace, TileID.Anvils,
                (ItemID.SharkFin, 10),
                (ItemID.Bone, 20),
                (ItemID.GoldBar, 8));

            // ------------------------------------------------------------
            // CLASS EMBLEMS - WALL OF FLESH
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.WarriorEmblem, TileID.MythrilAnvil,
                (ItemID.MythrilBar, 10),
                (ItemID.Bone, 15),
                (ItemID.SoulofNight, 5));

            RecipeHelper.Add(ItemID.RangerEmblem, TileID.MythrilAnvil,
                (ItemID.MythrilBar, 10),
                (ItemID.WoodenArrow, 100),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.SorcererEmblem, TileID.MythrilAnvil,
                (ItemID.MythrilBar, 10),
                (ItemID.FallenStar, 15),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.SummonerEmblem, TileID.MythrilAnvil,
                (ItemID.MythrilBar, 10),
                (ItemID.BeeWax, 10),
                (ItemID.SoulofNight, 5));

            // ------------------------------------------------------------
            // RANGED ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.MagicQuiver, TileID.MythrilAnvil,
                (ItemID.MythrilBar, 10),
                (ItemID.Silk, 10),
                (ItemID.WoodenArrow, 100),
                (ItemID.SoulofLight, 5));

            // ------------------------------------------------------------
            // SLIME ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.RoyalGel, TileID.WorkBenches,
                (ItemID.Gel, 75),
                (ItemID.PinkGel, 10),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.VolatileGelatin, TileID.MythrilAnvil,
                (ItemID.Gel, 50),
                (ItemID.PinkGel, 10),
                (ItemID.CrystalShard, 10));

            // ------------------------------------------------------------
            // POST-PLANTERA ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.Tabi, TileID.MythrilAnvil,
                (ItemID.Bone, 30),
                (ItemID.Ectoplasm, 5),
                (ItemID.Silk, 10));

            RecipeHelper.Add(ItemID.BlackBelt, TileID.MythrilAnvil,
                (ItemID.Bone, 50),
                (ItemID.Ectoplasm, 8),
                (ItemID.Silk, 10));


            // ------------------------------------------------------------
            // BOSS AND SPECIAL ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.BrainOfConfusion, TileID.Anvils,
                (ItemID.TissueSample, 15),
                (ItemID.CrimtaneBar, 15),
                (ItemID.Vertebrae, 10),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.WormScarf, TileID.Anvils,
                (ItemID.ShadowScale, 15),
                (ItemID.DemoniteBar, 18),
                (ItemID.RottenChunk, 10),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.HiveBackpack, TileID.Anvils,
                (ItemID.BeeWax, 15),
                (ItemID.HoneyComb, 1),
                (ItemID.Stinger, 8),
                (ItemID.HoneyBlock, 20));

            RecipeHelper.Add(ItemID.SporeSac, TileID.MythrilAnvil,
                (ItemID.GlowingMushroom, 50),
                (ItemID.JungleSpores, 25),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.PanicNecklace, TileID.Anvils,
                (ItemID.Topaz, 5),
                (ItemID.Silk, 10),
                (ItemID.GoldBar, 5));

            // Eye of the Golem.
            // Uses Temple and Golem-related materials.
            RecipeHelper.Add(ItemID.EyeoftheGolem, TileID.MythrilAnvil,
                (ItemID.LihzahrdPowerCell, 1),
                (ItemID.BeetleHusk, 8),
                (ItemID.LihzahrdBrick, 50),
                (ItemID.Ectoplasm, 10));

            // ------------------------------------------------------------
            // VOODOO DOLL AND BOSS SUMMONING ITEMS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.ClothierVoodooDoll, TileID.Anvils,
                (ItemID.Silk, 20),
                (ItemID.Bone, 20),
                (ItemID.ShadowScale, 8));

            // Guide Voodoo Doll.
            // Separate from accessories because it is used to summon
            // the Wall of Flesh.
            RecipeHelper.Add(ItemID.GuideVoodooDoll, TileID.Loom,
                (ItemID.Silk, 10),
                (ItemID.Bone, 15),
                (ItemID.HellstoneBar, 5));


            // ------------------------------------------------------------
            // DEBUFF-IMMUNITY AND RARE-DROP ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.AdhesiveBandage, TileID.Anvils,
                (ItemID.Silk, 10),
                (ItemID.BottledWater, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.ArmorPolish, TileID.MythrilAnvil,
                (ItemID.IronBar, 10),
                (ItemID.Bone, 25),
                (ItemID.CobaltBar, 5));

            RecipeHelper.Add(ItemID.Bezoar, TileID.Anvils,
                (ItemID.Stinger, 15),
                (ItemID.BottledWater, 5),
                (ItemID.Daybloom, 5));

            RecipeHelper.Add(ItemID.Blindfold, TileID.Anvils,
                (ItemID.Silk, 15),
                (ItemID.Obsidian, 10),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.Nazar, TileID.MythrilAnvil,
                (ItemID.Bone, 25),
                (ItemID.Ectoplasm, 5),
                (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.Vitamins, TileID.Anvils,
                (ItemID.Blinkroot, 10),
                (ItemID.BottledWater, 5),
                (ItemID.SilverBar, 10),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.PocketMirror, TileID.MythrilAnvil,
                (ItemID.Glass, 10),
                (ItemID.SilverBar, 12),
                (ItemID.Lens, 3),
                (ItemID.HallowedBar, 5));

            RecipeHelper.Add(ItemID.TrifoldMap, TileID.Anvils,
                (ItemID.Silk, 15),
                (ItemID.GoldBar, 10),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.Megaphone, TileID.Anvils,
                (ItemID.Glass, 10),
                (ItemID.Wire, 15),
                (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.FastClock, TileID.Anvils,
                (ItemID.GoldWatch, 1),
                (ItemID.Chain, 10),
                (ItemID.SoulofLight, 5));

            // ------------------------------------------------------------
            // VISION AND UTILITY ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.SpectreGoggles, TileID.MythrilAnvil,
                (ItemID.Glass, 10),
                (ItemID.Ectoplasm, 7));

            // ------------------------------------------------------------
            // OTHER RARE-DROP ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.JellyfishNecklace, TileID.Anvils,
                (ItemID.Gel, 30),
                (ItemID.Coral, 15),
                (ItemID.Chain, 5));


            // ------------------------------------------------------------
            // OLD ONE'S ARMY ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.SquireShield, TileID.MythrilAnvil,
                (ItemID.DefenderMedal, 15),
                (ItemID.HallowedBar, 12),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.HuntressBuckler, TileID.MythrilAnvil,
                (ItemID.DefenderMedal, 15),
                (ItemID.HallowedBar, 12),
                (ItemID.PixieDust, 20));

            RecipeHelper.Add(ItemID.ApprenticeScarf, TileID.MythrilAnvil,
                (ItemID.DefenderMedal, 15),
                (ItemID.Silk, 15),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.MonkBelt, TileID.MythrilAnvil,
                (ItemID.DefenderMedal, 15),
                (ItemID.Leather, 10),
                (ItemID.HallowedBar, 10));


            // ------------------------------------------------------------
            // TREASURE AND COIN ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.TreasureMagnet, TileID.MythrilAnvil,
                (ItemID.LihzahrdBrick, 25),
                (ItemID.GoldBar, 15),
                (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.DiscountCard, TileID.MythrilAnvil,
                (ItemID.GoldCoin, 25),
                (ItemID.GoldBar, 15),
                (ItemID.HallowedBar, 10),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.LuckyCoin, TileID.Anvils,
                (ItemID.GoldCoin, 50),
                (ItemID.PlatinumCoin, 2),
                (ItemID.GoldBar, 10),
                (ItemID.SoulofMight, 8));


            // ------------------------------------------------------------
            // ADDITIONAL MIMIC ACCESSORY DROPS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.PutridScent, TileID.Anvils,
                (ItemID.VilePowder, 30),
                (ItemID.ShadowScale, 10),
                (ItemID.DemoniteBar, 12));

            RecipeHelper.Add(ItemID.FleshKnuckles, TileID.Anvils,
                (ItemID.CrimtaneBar, 15),
                (ItemID.TissueSample, 10),
                (ItemID.Chain, 5));

            RecipeHelper.Add(ItemID.PhilosophersStone, TileID.Anvils,
                (ItemID.LifeCrystal, 3),
                (ItemID.GoldBar, 15),
                (ItemID.FallenStar, 8),
                (ItemID.SoulofLight, 6));


            // ------------------------------------------------------------
            // FISHING AND INFORMATION ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.MetalDetector, TileID.Anvils,
                (ItemID.GoldBar, 15),
                (ItemID.Chain, 10),
                (ItemID.LifeCrystal, 1),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.LifeformAnalyzer, TileID.TinkerersWorkbench,
                (ItemID.Glass, 10),
                (ItemID.GoldBar, 8),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.Stopwatch, TileID.TinkerersWorkbench,
                (ItemID.GoldWatch, 1),
                (ItemID.Chain, 5),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.DPSMeter, TileID.Anvils,
                (ItemID.Wire, 10),
                (ItemID.GoldBar, 7));

            // ------------------------------------------------------------
            // FISH FINDER COMPONENTS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.WeatherRadio, TileID.TinkerersWorkbench,
                (ItemID.Cloud, 20),
                (ItemID.GoldBar, 10),
                (ItemID.FallenStar, 5),
                (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.Sextant, TileID.TinkerersWorkbench,
                (ItemID.FallenStar, 10),
                (ItemID.GoldBar, 10),
                (ItemID.Seashell, 10));

            RecipeHelper.Add(ItemID.FishermansGuide, TileID.TinkerersWorkbench,
                (ItemID.Fish, 5),
                (ItemID.Coral, 10),
                (ItemID.GoldBar, 10),
                (ItemID.FallenStar, 5));

            // ------------------------------------------------------------
            // FISHING ACCESSORIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.TackleBox, TileID.TinkerersWorkbench,
                (ItemID.FishingPotion, 5),
                (ItemID.GoldBar, 10),
                (ItemID.Chain, 5));

            RecipeHelper.Add(ItemID.LavaFishingHook, TileID.Anvils,
                (ItemID.HellstoneBar, 15),
                (ItemID.Obsidian, 25),
                (ItemID.LavaBucket, 1),
                (ItemID.Ectoplasm, 3));
        }
    }
}