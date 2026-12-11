using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Craft Everything recipes for dropped, crafted, event,
    /// and quest-related clothing and vanity outfits.
    /// NPC shop purchases belong in NPCShopItems.cs.
    /// </summary>
    public class NPCClothes : ModSystem
    {
        public override void AddRecipes()
        {
            // ============================================================
            // MINING CLOTHING
            // ============================================================

            RecipeHelper.Add(ItemID.MiningShirt, TileID.Loom,
                (ItemID.Silk, 12), (ItemID.IronBar, 8),
                (ItemID.Cobweb, 20), (ItemID.Bone, 10));

            RecipeHelper.Add(ItemID.MiningPants, TileID.Loom,
                (ItemID.Silk, 10), (ItemID.IronBar, 6),
                (ItemID.Cobweb, 15), (ItemID.Bone, 10));

            // ============================================================
            // CLOTHIER OUTFITS
            // ============================================================

            RecipeHelper.Add(ItemID.RedHat, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.BlackThread, 3),
                (ItemID.GoldBar, 2));

            RecipeHelper.Add(ItemID.ClothierJacket, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.ClothierPants, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            // Familiar set.
            RecipeHelper.Add(ItemID.FamiliarWig, TileID.Loom,
                (ItemID.Silk, 10), (ItemID.Gel, 10));

            RecipeHelper.Add(ItemID.FamiliarShirt, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.Gel, 10));

            RecipeHelper.Add(ItemID.FamiliarPants, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.Gel, 10));

            // Plumber set.
            RecipeHelper.Add(ItemID.PlumbersHat, TileID.Loom,
                (ItemID.Silk, 10), (ItemID.RedDye, 2),
                (ItemID.BlackThread, 2));

            RecipeHelper.Add(ItemID.PlumbersShirt, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.RedDye, 3),
                (ItemID.BlueDye, 3), (ItemID.BlackThread, 3));

            RecipeHelper.Add(ItemID.PlumbersPants, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.RedDye, 3),
                (ItemID.BlueDye, 3), (ItemID.BlackThread, 3));

            // Summer, tuxedo, and doctor's outfits.
            RecipeHelper.Add(ItemID.SummerHat, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.PalmWood, 10));

            RecipeHelper.Add(ItemID.WhiteTuxedoShirt, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.WhiteTuxedoPants, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.TheDoctorsShirt, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.TheDoctorsPants, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 8));

            // Wizard and Guy Fawkes vanity items.
            RecipeHelper.Add(ItemID.WizardsHat, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.PurpleDye, 3),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.GuyFawkesMask, TileID.Anvils,
                (ItemID.Silk, 10), (ItemID.Bone, 20),
                (ItemID.GoldBar, 3));

            // Witch set.
            RecipeHelper.Add(ItemID.WitchHat, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.BlackDye, 3),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.WitchDress, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackDye, 5),
                (ItemID.Ectoplasm, 3));

            RecipeHelper.Add(ItemID.WitchBoots, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.BlackDye, 3),
                (ItemID.Leather, 5));

            // ============================================================
            // NURSE AND CYBORG OUTFITS
            // ============================================================

            RecipeHelper.Add(ItemID.NurseHat, TileID.Loom,
                (ItemID.Silk, 10), (ItemID.SilverDye, 3),
                (ItemID.HealingPotion, 3));

            RecipeHelper.Add(ItemID.NurseShirt, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.SilverDye, 5),
                (ItemID.HealingPotion, 3));

            RecipeHelper.Add(ItemID.NursePants, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.SilverDye, 5),
                (ItemID.HealingPotion, 3));

            RecipeHelper.Add(ItemID.CyborgHelmet, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Glass, 10),
                (ItemID.Wire, 10));

            RecipeHelper.Add(ItemID.CyborgShirt, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.IronBar, 5),
                (ItemID.Wire, 5));

            RecipeHelper.Add(ItemID.CyborgPants, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.IronBar, 5),
                (ItemID.Wire, 5));

            // ============================================================
            // DYE TRADER / DRYAD OUTFITS
            // ============================================================

            RecipeHelper.Add(ItemID.DyeTraderRobe, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.PurpleDye, 5),
                (ItemID.BlackDye, 3));

            RecipeHelper.Add(ItemID.DyeTraderTurban, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.PurpleDye, 5),
                (ItemID.GoldBar, 3));

            RecipeHelper.Add(ItemID.DryadCoverings, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.JungleSpores, 15),
                (ItemID.Vine, 5));

            RecipeHelper.Add(ItemID.DryadLoincloth, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.JungleSpores, 15),
                (ItemID.Vine, 5));

            // ============================================================
            // TRUFFLE OUTFITS
            // ============================================================

            RecipeHelper.Add(ItemID.MushroomCap, TileID.Loom,
                (ItemID.GlowingMushroom, 20), (ItemID.Silk, 8),
                (ItemID.Mushroom, 10));

            RecipeHelper.Add(ItemID.MushroomHat, TileID.Loom,
                (ItemID.GlowingMushroom, 30), (ItemID.Silk, 10),
                (ItemID.Mushroom, 15));

            RecipeHelper.Add(ItemID.MushroomVest, TileID.Loom,
                (ItemID.GlowingMushroom, 40), (ItemID.Silk, 15),
                (ItemID.Mushroom, 20));

            RecipeHelper.Add(ItemID.MushroomPants, TileID.Loom,
                (ItemID.GlowingMushroom, 35), (ItemID.Silk, 12),
                (ItemID.Mushroom, 15));

            // ============================================================
            // ANGLER QUEST CLOTHING
            // ============================================================

            RecipeHelper.Add(ItemID.AnglerHat, TileID.Loom,
                (ItemID.Silk, 10), (ItemID.Coral, 5),
                (ItemID.FishingPotion, 2));

            RecipeHelper.Add(ItemID.AnglerVest, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.Coral, 5),
                (ItemID.FishingPotion, 2));

            RecipeHelper.Add(ItemID.AnglerPants, TileID.Loom,
                (ItemID.Silk, 20), (ItemID.Coral, 5),
                (ItemID.FishingPotion, 2));

            // ============================================================
            // GROOM AND BRIDE
            // ============================================================

            RecipeHelper.Add(ItemID.FallenTuxedoShirt, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.FallenTuxedoPants, TileID.Loom,
                (ItemID.Silk, 25), (ItemID.BlackThread, 5),
                (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.TheBrideHat, TileID.Loom,
                (ItemID.Silk, 15), (ItemID.SilverDye, 5),
                (ItemID.GoldBar, 3));

            RecipeHelper.Add(ItemID.TheBrideDress, TileID.Loom,
                (ItemID.Silk, 30), (ItemID.SilverDye, 8),
                (ItemID.GoldBar, 5));
        }
    }
}