
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Shared recipe registration helpers for all recipe files.
    /// </summary>
    public static class RecipeHelper
    {
        /// <summary>
        /// Registers a recipe if the result does not already
        /// have a registered recipe.
        /// </summary>
        public static void Add(
            int resultType,
            int station,
            params (int itemType, int stack)[] ingredients)
        {
            Add(resultType, station, false, ingredients);
        }

        /// <summary>
        /// Registers a recipe.
        /// allowAdditionalRecipes permits another recipe for
        /// an item that is already craftable.
        /// Use station = -1 for crafting by hand.
        /// </summary>
        public static void Add(
            int resultType,
            int station,
            bool allowAdditionalRecipes,
            params (int itemType, int stack)[] ingredients)
        {
            if (resultType <= ItemID.None)
                return;

            if (!allowAdditionalRecipes && HasRecipe(resultType))
                return;

            // Validate ingredients before creating the recipe.
            foreach (var ingredient in ingredients)
            {
                if (ingredient.itemType <= ItemID.None ||
                    ingredient.stack <= 0)
                {
                    return;
                }
            }

            Recipe recipe = Recipe.Create(resultType);

            foreach (var ingredient in ingredients)
            {
                recipe.AddIngredient(
                    ingredient.itemType,
                    ingredient.stack);
            }

            if (station >= 0)
                recipe.AddTile(station);

            recipe.Register();
        }

        /// <summary>
        /// Checks whether an item already has a registered recipe.
        /// </summary>
        private static bool HasRecipe(int itemType)
        {
            if (Main.recipe == null)
                return false;

            for (int i = 0;
                 i < Recipe.numRecipes && i < Main.recipe.Length;
                 i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe != null &&
                    recipe.createItem != null &&
                    recipe.createItem.type == itemType)
                {
                    return true;
                }
            }

            return false;
        }

    }
}
