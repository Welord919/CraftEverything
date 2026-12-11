using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Craft Everything recipes for non-clothing items sold by NPCs or
    /// obtained as NPC-gated utility/equipment rewards.
    /// Clothing and vanity outfits are organized separately in NPCClothes.cs.
    /// All recipes use the shared RecipeHelper.
    /// </summary>
    public class NPCShopItems : ModSystem
    {
        public override void AddRecipes()
        {
            RecipeHelper.Add(ItemID.MiningHelmet, TileID.Anvils,
    (ItemID.IronBar, 10), (ItemID.Torch, 10), (ItemID.Glass, 5));

            RecipeHelper.Add(ItemID.Safe, TileID.Anvils,
                (ItemID.IronBar, 20), (ItemID.GoldBar, 10), (ItemID.Obsidian, 10));

            RecipeHelper.Add(ItemID.GoldDust, TileID.Anvils,
                (ItemID.GoldOre, 10), (ItemID.SandBlock, 20));

            RecipeHelper.Add(ItemID.SharpeningStation, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.StoneBlock, 20));

            RecipeHelper.Add(ItemID.DiscoBall, TileID.Anvils,
                (ItemID.Glass, 20), (ItemID.SilverBar, 10));

            RecipeHelper.Add(ItemID.PinWheel, TileID.WorkBenches,
                (ItemID.Wood, 10), (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.DrumSet, TileID.WorkBenches,
                (ItemID.Wood, 30), (ItemID.IronBar, 5), (ItemID.Silk, 10));

            RecipeHelper.Add(ItemID.DrumStick, TileID.WorkBenches,
                (ItemID.Wood, 5));


            // ============================================================
            // MECHANIC: ADDITIONAL MECHANISMS
            // ============================================================

            RecipeHelper.Add(ItemID.YellowPressurePlate, TileID.Anvils,
                (ItemID.IronBar, 3), (ItemID.YellowDye, 1), (ItemID.Wire, 2));

            RecipeHelper.Add(ItemID.OrangePressurePlate, TileID.Anvils,
                (ItemID.IronBar, 3), (ItemID.OrangeDye, 1), (ItemID.Wire, 2));

            RecipeHelper.Add(ItemID.ProjectilePressurePad, TileID.Anvils,
                (ItemID.IronBar, 5), (ItemID.Wire, 10), (ItemID.Glass, 5));

            RecipeHelper.Add(ItemID.BoosterTrack, TileID.Anvils,
                (ItemID.IronBar, 5), (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.WirePipe, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Wire, 20));

            RecipeHelper.Add(ItemID.PixelBox, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Glass, 10), (ItemID.Wire, 15));

            RecipeHelper.Add(ItemID.LaserRuler, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.MechanicalLens, TileID.Anvils,
                (ItemID.IronBar, 8), (ItemID.Lens, 3), (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.EngineeringHelmet, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Glass, 5), (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.WireBulb, TileID.Anvils,
                (ItemID.Glass, 5), (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.TimerOneHalfSecond, TileID.Anvils,
                (ItemID.IronBar, 5), (ItemID.Wire, 10), (ItemID.Glass, 3));

            RecipeHelper.Add(ItemID.TimerOneFourthSecond, TileID.Anvils,
                (ItemID.IronBar, 5), (ItemID.Wire, 15), (ItemID.Glass, 5));

            RecipeHelper.Add(ItemID.SpectreGoggles, TileID.Anvils,
                (ItemID.Glass, 10), (ItemID.Ectoplasm, 5), (ItemID.SoulofSight, 5));

            // Correct Presserator identifier.
            RecipeHelper.Add(ItemID.ActuationAccessory, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Wire, 10), (ItemID.Glass, 5));


            // ============================================================
            // CYBORG: ADDITIONAL ROCKET AMMUNITION
            // ============================================================

            RecipeHelper.Add(ItemID.ClusterRocketI, TileID.Anvils,
                (ItemID.RocketI, 25), (ItemID.Bomb, 5));

            RecipeHelper.Add(ItemID.ClusterRocketII, TileID.Anvils,
                (ItemID.RocketIII, 25), (ItemID.Dynamite, 5));


            // ============================================================
            // DRYAD: ADDITIONAL PLANTING ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.Acorn, TileID.WorkBenches,
                (ItemID.Wood, 5), (ItemID.Daybloom, 1));

            RecipeHelper.Add(ItemID.DayBloomPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.MoonglowPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.BlinkrootPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.WaterleafPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.FireBlossomPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.ShiverthornPlanterBox, TileID.Anvils,
                (ItemID.ClayBlock, 6), (ItemID.Wood, 2));


            // ============================================================
            // PARTY GIRL: DECORATIONS
            // ============================================================

            RecipeHelper.Add(ItemID.Football, TileID.WorkBenches,
                (ItemID.Leather, 10), (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.PartyMinecart, TileID.Anvils,
                (ItemID.IronBar, 20), (ItemID.Wood, 50),
                (ItemID.Silk, 20), (ItemID.Confetti, 20));

            RecipeHelper.Add(ItemID.KiteSpectrum, TileID.WorkBenches,
                (ItemID.Silk, 15), (ItemID.Wood, 10),
                (ItemID.FallenStar, 3));


            // ============================================================
            // PIRATE: SHOP ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.Cannon, TileID.Anvils,
                (ItemID.IronBar, 30), (ItemID.ExplosivePowder, 20),
                (ItemID.Wood, 20));

            RecipeHelper.Add(ItemID.Cannonball, TileID.Anvils,
                (ItemID.IronBar, 1), (ItemID.StoneBlock, 5));

            RecipeHelper.Add(ItemID.Sail, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.Wood, 10));

            // ============================================================
            // GOLFER: GOLF EQUIPMENT
            // ============================================================

            RecipeHelper.Add(ItemID.GolfClubIron, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Wood, 10));

            RecipeHelper.Add(ItemID.GolfClubPutter, TileID.Anvils,
                (ItemID.IronBar, 8), (ItemID.Wood, 10));

            RecipeHelper.Add(ItemID.GolfClubWedge, TileID.Anvils,
                (ItemID.IronBar, 8), (ItemID.Wood, 10));

            RecipeHelper.Add(ItemID.GolfClubDriver, TileID.Anvils,
                (ItemID.IronBar, 12), (ItemID.Wood, 15));

            RecipeHelper.Add(ItemID.GolfBall, TileID.WorkBenches,
                (ItemID.Gel, 5), (ItemID.Silk, 1));

            RecipeHelper.Add(ItemID.GolfTee, TileID.WorkBenches,
                (ItemID.Wood, 2));

            RecipeHelper.Add(ItemID.GolfCup, TileID.Anvils,
                (ItemID.IronBar, 3), (ItemID.StoneBlock, 5));

            RecipeHelper.Add(ItemID.GolfWhistle, TileID.Anvils,
                (ItemID.IronBar, 3), (ItemID.Bone, 5));

            RecipeHelper.Add(ItemID.LawnMower, TileID.Anvils,
                (ItemID.IronBar, 15), (ItemID.Wood, 10));


            // ============================================================
            // SKELETON MERCHANT: ADDITIONAL SHOP ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.WoodenBoomerang, TileID.WorkBenches,
                (ItemID.Wood, 20), (ItemID.IronBar, 3));

            RecipeHelper.Add(ItemID.Radar, TileID.Anvils,
                (ItemID.IronBar, 8), (ItemID.Glass, 5), (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.CordageGuide, TileID.WorkBenches,
                (ItemID.Book, 1), (ItemID.Vine, 5), (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.BoneTorch, TileID.WorkBenches,
                (ItemID.Bone, 1), (ItemID.Torch, 1));


            // ============================================================
            // TRAVELING MERCHANT: ADDITIONAL SHOP ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.UltrabrightTorch, TileID.WorkBenches,
                (ItemID.Torch, 10), (ItemID.GlowingMushroom, 5),
                (ItemID.FallenStar, 2));

            RecipeHelper.Add(ItemID.SittingDucksFishingRod, TileID.Anvils,
                (ItemID.Wood, 20), (ItemID.Silk, 15), (ItemID.GoldBar, 5));


            // ============================================================
            // ZOOLOGIST: ADDITIONAL SHOP ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.VanityTreeSakuraSeed, TileID.WorkBenches,
                (ItemID.Wood, 10), (ItemID.Acorn, 5), (ItemID.PinkDye, 2));

            RecipeHelper.Add(ItemID.VanityTreeYellowWillowSeed, TileID.WorkBenches,
                (ItemID.Wood, 10), (ItemID.Acorn, 5), (ItemID.YellowDye, 2));


            // ============================================================
            // PRINCESS: SHOP ACCESSORIES
            // ============================================================

            RecipeHelper.Add(ItemID.GlassSlipper, TileID.Anvils,
                (ItemID.Glass, 20), (ItemID.PixieDust, 10), (ItemID.Silk, 5));

            RecipeHelper.Add(ItemID.RoyalScepter, TileID.Anvils,
                (ItemID.GoldBar, 15), (ItemID.Ruby, 5), (ItemID.PixieDust, 10));


            // ============================================================
            // STEAMPUNKER: ADDITIONAL SHOP ITEMS
            // ============================================================

            RecipeHelper.Add(ItemID.TeleportationPylonPurity, TileID.Anvils,
                (ItemID.Wood, 100), (ItemID.Acorn, 20), (ItemID.GoldBar, 10));
        }
    }
}
