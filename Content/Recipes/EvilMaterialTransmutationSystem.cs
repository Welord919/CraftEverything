using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Allows Corruption and Crimson exclusive crafting materials to be
    /// exchanged after defeating the world's evil boss.
    /// </summary>
    public class EvilMaterialTransmutationSystem : ModSystem
    {
        public override void AddRecipes()
        {
            AddReciprocalConversion(
                ItemID.DemoniteBar,
                ItemID.CrimtaneBar,
                1,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu");

            AddReciprocalConversion(
                ItemID.ShadowScale,
                ItemID.TissueSample,
                1,
                "AfterEvilBoss",
                "After defeating the Eater of Worlds or Brain of Cthulhu");
        }

        private static void AddReciprocalConversion(
            int firstItem,
            int secondItem,
            int amount,
            string conditionKey,
            string conditionDescription)
        {
            LocalizedText requirement = Language.GetOrRegister(
                "Mods.CraftEverything.Conditions." + conditionKey,
                () => conditionDescription);

            AddConversion(secondItem, firstItem, amount, requirement);
            AddConversion(firstItem, secondItem, amount, requirement);
        }

        private static void AddConversion(
            int resultType,
            int ingredientType,
            int amount,
            LocalizedText requirement)
        {
            Recipe.Create(resultType)
                .AddIngredient(ingredientType, amount)
                .AddTile(TileID.Anvils)
                .AddCondition(requirement, () => NPC.downedBoss2)
                .AddDecraftCondition(requirement, () => NPC.downedBoss2)
                .Register();
        }
    }
}
