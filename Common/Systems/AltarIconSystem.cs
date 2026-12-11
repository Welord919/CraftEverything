using Terraria;
using Terraria.ModLoader;
using CraftEverything.Common.Players;

namespace CraftEverything.Common.Systems
{
    /// <summary>
    /// Applies portable Demon/Crimson Altar access at the exact point Terraria
    /// evaluates recipe availability.
    /// </summary>
    public class AltarIconSystem : ModSystem
    {
        public override void Load()
        {
            On_Player.AdjTiles += OnPlayerAdjTiles;
            On_Recipe.FindRecipes += OnFindRecipes;
        }

        public override void Unload()
        {
            On_Player.AdjTiles -= OnPlayerAdjTiles;
            On_Recipe.FindRecipes -= OnFindRecipes;
        }

        private static void OnPlayerAdjTiles(
            On_Player.orig_AdjTiles orig,
            Player player)
        {
            orig(player);
            player.GetModPlayer<AltarIconPlayer>().ApplyAltarCraftingAccess();
        }

        private static void OnFindRecipes(
            On_Recipe.orig_FindRecipes orig,
            bool canDelayCheck)
        {
            if (Main.LocalPlayer != null && Main.LocalPlayer.active)
                Main.LocalPlayer.GetModPlayer<AltarIconPlayer>().ApplyAltarCraftingAccess();

            orig(canDelayCheck);
        }
    }
}
