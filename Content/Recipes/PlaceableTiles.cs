using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Craft Everything recipes for special crafting stations,
    /// utility tiles, and otherwise unobtainable furniture.
    /// All recipes use the shared RecipeHelper.
    /// </summary>
    public class PlaceableTiles : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // EXPLORATION AND WORLD-GENERATION ITEMS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.Extractinator, TileID.Anvils,
                (ItemID.IronBar, 20),
                (ItemID.StoneBlock, 100),
                (ItemID.SiltBlock, 50),
                (ItemID.Glass, 15));

            RecipeHelper.Add(ItemID.LivingLoom, TileID.WorkBenches,
                (ItemID.Wood, 100),
                (ItemID.Vine, 15),
                (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.SkyMill, TileID.MythrilAnvil,
                (ItemID.SunplateBlock, 50),
                (ItemID.Cloud, 25),
                (ItemID.Feather, 5),
                (ItemID.SoulofFlight, 5));

            RecipeHelper.Add(ItemID.IceMachine, TileID.MythrilAnvil,
                (ItemID.IceBlock, 100),
                (ItemID.SnowBlock, 50),
                (ItemID.FrostCore, 2),
                (ItemID.SoulofNight, 5));

            // ------------------------------------------------------------
            // SPECIAL FURNACES AND PROCESSING STATIONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.GlassKiln, TileID.Anvils,
                (ItemID.Glass, 30),
                (ItemID.IronBar, 10),
                (ItemID.Torch, 5));

            RecipeHelper.Add(ItemID.LihzahrdFurnace, TileID.MythrilAnvil,
                (ItemID.LihzahrdBrick, 100),
                (ItemID.ChlorophyteBar, 20),
                (ItemID.Ectoplasm, 10),
                (ItemID.SoulofFright, 5));

            RecipeHelper.Add(ItemID.SteampunkBoiler, TileID.MythrilAnvil,
                (ItemID.Cog, 30),
                (ItemID.IronBar, 20),
                (ItemID.Wire, 30),
                (ItemID.SoulofMight, 5));

            RecipeHelper.Add(ItemID.HoneyDispenser, TileID.Anvils,
                (ItemID.HoneyBlock, 100),
                (ItemID.BeeWax, 15),
                (ItemID.HoneyComb, 5),
                (ItemID.GoldBar, 10));

            // ------------------------------------------------------------
            // DUNGEON AND BONE FURNITURE STATIONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.BoneWelder, TileID.MythrilAnvil,
                (ItemID.Bone, 100),
                (ItemID.IronBar, 15),
                (ItemID.Ectoplasm, 5),
                (ItemID.SoulofNight, 5));

            RecipeHelper.Add(ItemID.AlchemyTable, TileID.Anvils,
                (ItemID.StoneBlock, 50),
                (ItemID.Book, 1),
                (ItemID.Glass, 10),
                (ItemID.Bone, 10));

            RecipeHelper.Add(ItemID.BewitchingTable, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.Bone, 15),
                (ItemID.Silk, 5));

            // ------------------------------------------------------------
            // BIOME CRAFTING STATIONS
            // ------------------------------------------------------------

            // Keep the tModLoader ItemID spelling: FleshCloningVaat.
            RecipeHelper.Add(ItemID.FleshCloningVaat,
                TileID.Anvils, true,
                (ItemID.FleshBlock, 100),
                (ItemID.CrimtaneBar, 15),
                (ItemID.TissueSample, 10),
                (ItemID.SoulofNight, 5));

            RecipeHelper.Add(ItemID.BlendOMatic, TileID.Anvils,
                (ItemID.IronBar, 15),
                (ItemID.SandBlock, 50),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.MeatGrinder, TileID.Anvils,
                (ItemID.IronBar, 15),
                (ItemID.Bone, 25),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.Solidifier, TileID.Anvils,
                (ItemID.IronBar, 15),
                (ItemID.Gel, 50),
                (ItemID.PinkGel, 5));

            // ------------------------------------------------------------
            // MAGIC AND CLASS STATIONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.CrystalBall, TileID.Anvils,
                (ItemID.Glass, 20),
                (ItemID.GoldBar, 10),
                (ItemID.FallenStar, 5),
                (ItemID.ManaCrystal, 1));

            RecipeHelper.Add(ItemID.ImbuingStation, TileID.WorkBenches,
                (ItemID.Wood, 20),
                (ItemID.JungleSpores, 10),
                (ItemID.Stinger, 5));

            RecipeHelper.Add(ItemID.WarTable, TileID.MythrilAnvil,
                (ItemID.Wood, 30),
                (ItemID.DefenderMedal, 10),
                (ItemID.HallowedBar, 10));

            // ------------------------------------------------------------
            // HARDMODE AND POST-PLANTERA STATIONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.Autohammer, TileID.MythrilAnvil,
                (ItemID.ShroomiteBar, 20),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.Ectoplasm, 5));

            // ------------------------------------------------------------
            // SEASONAL FURNITURE AND STATIONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.Cauldron, TileID.Anvils,
                (ItemID.IronBar, 10),
                (ItemID.Pumpkin, 20),
                (ItemID.Torch, 5));


            // ============================================================
            // DUNGEON FURNITURE
            // ============================================================
            //
            // Most colored Dungeon furniture is normally found as loot.
            // These recipes allow all three Dungeon color variants to be
            // crafted using their matching brick, Bone, and Silk.
            //
            // Dungeon Chests, Sinks, and Platforms are not included here
            // because they already have vanilla crafting recipes.
            // ============================================================

            // ------------------------------------------------------------
            // BLUE DUNGEON FURNITURE
            // ------------------------------------------------------------

            AddDungeonFurniture(ItemID.BlueDungeonBathtub, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonBed, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonBookcase, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonCandelabra, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonCandle, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonChair, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonChandelier, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonDoor, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonDresser, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonLamp, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonPiano, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonSofa, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonTable, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonVase, ItemID.BlueBrick);
            AddDungeonFurniture(ItemID.BlueDungeonWorkBench, ItemID.BlueBrick);

            // ------------------------------------------------------------
            // GREEN DUNGEON FURNITURE
            // ------------------------------------------------------------

            AddDungeonFurniture(ItemID.GreenDungeonBathtub, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonBed, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonBookcase, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonCandelabra, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonCandle, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonChair, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonChandelier, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonDoor, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonDresser, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonLamp, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonPiano, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonSofa, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonTable, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonVase, ItemID.GreenBrick);
            AddDungeonFurniture(ItemID.GreenDungeonWorkBench, ItemID.GreenBrick);

            // ------------------------------------------------------------
            // PINK DUNGEON FURNITURE
            // ------------------------------------------------------------

            AddDungeonFurniture(ItemID.PinkDungeonBathtub, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonBed, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonBookcase, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonCandelabra, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonCandle, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonChair, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonChandelier, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonDoor, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonDresser, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonLamp, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonPiano, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonSofa, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonTable, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonVase, ItemID.PinkBrick);
            AddDungeonFurniture(ItemID.PinkDungeonWorkBench, ItemID.PinkBrick);
        }

        // ------------------------------------------------------------
        // SHARED DUNGEON FURNITURE RECIPE
        // ------------------------------------------------------------

        private static void AddDungeonFurniture(int itemType, int brickType)
        {
            RecipeHelper.Add(itemType, TileID.WorkBenches,
                (brickType, 12),
                (ItemID.Bone, 5),
                (ItemID.Silk, 5));
        }
    }
}