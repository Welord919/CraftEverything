using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds recipes for basic materials that are normally found,
    /// harvested, or obtained as enemy drops.
    /// Also allows alternate wood types to be made from regular Wood
    /// and matching biome materials.
    /// </summary>
    public class Materials : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // BASIC MATERIALS
            // ------------------------------------------------------------

            // Lens.
            RecipeHelper.Add(ItemID.Lens, TileID.WorkBenches,
                (ItemID.Glass, 3),
                (ItemID.Gel, 2));

            // Nature's Gift.
            RecipeHelper.Add(ItemID.NaturesGift, TileID.WorkBenches,
                (ItemID.JungleSpores, 10),
                (ItemID.JungleGrassSeeds, 6),
                (ItemID.Daybloom, 8));

            // Rope.
            RecipeHelper.Add(ItemID.Rope, TileID.WorkBenches,
                (ItemID.Cobweb, 3),
                (ItemID.Wood, 1));

            // Nanites are a post-Golem Martian Madness material.  This is an
            // explicit recipe rather than a rarity-based progression rule.
            RecipeHelper.Add(ItemID.Nanites, TileID.MythrilAnvil,
                (ItemID.MartianConduitPlating, 10),
                (ItemID.Ectoplasm, 2));

            // Renewable base Wood for skyblock-style worlds. Acorns can also
            // be crafted from Wood in NPCShopItems.cs, allowing a sustainable
            // Wood/Acorn cycle without relying on an NPC shop.
            Recipe.Create(ItemID.Wood, 5)
                .AddIngredient(ItemID.Acorn, 1)
                .AddIngredient(ItemID.DirtBlock, 5)
                .AddTile(TileID.WorkBenches)
                .Register();

            // ------------------------------------------------------------
            // ALTERNATE WOOD TYPES
            // ------------------------------------------------------------

            // Boreal Wood - underground snow and ice.
            RecipeHelper.Add(ItemID.BorealWood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.IceBlock, 25));

            // Rich Mahogany - underground jungle.
            RecipeHelper.Add(ItemID.RichMahogany, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.MudBlock, 25),
                (ItemID.JungleSpores, 5));

            // Palm Wood - underground desert.
            RecipeHelper.Add(ItemID.PalmWood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.Sandstone, 25));

            // Ebonwood - Corruption.
            RecipeHelper.Add(ItemID.Ebonwood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.EbonstoneBlock, 25));

            // Shadewood - Crimson.
            RecipeHelper.Add(ItemID.Shadewood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.CrimsandBlock, 25));

            // Pearlwood - Hallow.
            RecipeHelper.Add(ItemID.Pearlwood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.PearlstoneBlock, 25));

            // Ash Wood - Underworld.
            RecipeHelper.Add(ItemID.AshWood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.AshBlock, 25));

            // ------------------------------------------------------------
            // SPECIAL WOOD TYPES
            // ------------------------------------------------------------

            // Dynasty Wood - replaces the Traveling Merchant requirement.
            RecipeHelper.Add(ItemID.DynastyWood, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.Silk, 5),
                (ItemID.GoldBar, 5));

            // Spooky Wood - keeps a Pumpkin Moon material requirement.
            RecipeHelper.Add(ItemID.SpookyWood, TileID.MythrilAnvil,
                (ItemID.Wood, 25),
                (ItemID.Pumpkin, 15),
                (ItemID.Ectoplasm, 5));

            // Bamboo - underground jungle materials.
            RecipeHelper.Add(ItemID.BambooBlock, TileID.WorkBenches,
                (ItemID.Wood, 25),
                (ItemID.MudBlock, 25),
                (ItemID.JungleSpores, 5));
        }
    }
}