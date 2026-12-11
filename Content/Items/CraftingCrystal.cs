using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Items
{
    /// <summary>
    /// Portable access to every tile-based crafting station.
    /// </summary>
    public class CraftingCrystal : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.buyPrice(platinum: 25);
            Item.rare = ItemRarityID.Red;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<Common.Players.AltarIconPlayer>()
                .EnableAllCraftingStations();
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            // The crystal is made by combining the collectible stations it
            // replaces. Demon/Crimson Altars are world tiles and therefore
            // cannot be consumed as item ingredients.
            recipe.AddIngredient(ItemID.WorkBench);
            recipe.AddIngredient(ItemID.Furnace);
            recipe.AddIngredient(ItemID.IronAnvil);
            recipe.AddIngredient(ItemID.MythrilAnvil);
            recipe.AddIngredient(ItemID.Hellforge);
            recipe.AddIngredient(ItemID.TinkerersWorkshop);
            recipe.AddIngredient(ItemID.Sawmill);
            recipe.AddIngredient(ItemID.Loom);
            recipe.AddIngredient(ItemID.CookingPot);
            recipe.AddIngredient(ItemID.HeavyWorkBench);
            recipe.AddIngredient(ItemID.AlchemyTable);
            recipe.AddIngredient(ItemID.ImbuingStation);
            recipe.AddIngredient(ItemID.DyeVat);
            recipe.AddIngredient(ItemID.Keg);
            recipe.AddIngredient(ItemID.Barrel);
            recipe.AddIngredient(ItemID.Extractinator);
            recipe.AddIngredient(ItemID.MeatGrinder);
            recipe.AddIngredient(ItemID.BlendOMatic);
            recipe.AddIngredient(ItemID.IceMachine);
            recipe.AddIngredient(ItemID.BoneWelder);
            recipe.AddIngredient(ItemID.GlassKiln);
            recipe.AddIngredient(ItemID.LivingLoom);
            recipe.AddIngredient(ItemID.SkyMill);
            recipe.AddIngredient(ItemID.LihzahrdFurnace);
            recipe.AddIngredient(ItemID.Autohammer);
            recipe.AddIngredient(ItemID.LunarCraftingStation);
            recipe.AddIngredient(ItemID.CrystalBall);
            recipe.AddIngredient(ItemID.BewitchingTable);
            recipe.AddIngredient(ItemID.WarTable);
            recipe.AddIngredient(ItemID.SteampunkBoiler);

            recipe.AddIngredient(ItemID.LunarBar, 20);
            recipe.AddIngredient(ItemID.FragmentSolar, 10);
            recipe.AddIngredient(ItemID.FragmentVortex, 10);
            recipe.AddIngredient(ItemID.FragmentNebula, 10);
            recipe.AddIngredient(ItemID.FragmentStardust, 10);
            recipe.AddTile(TileID.LunarCraftingStation);
            recipe.Register();
        }
    }
}
