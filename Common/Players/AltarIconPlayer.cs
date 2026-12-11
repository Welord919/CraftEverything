using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CraftEverything.Content.Items;

namespace CraftEverything.Common.Players
{
    /// <summary>
    /// Provides portable crafting-station access for Altar Icon and
    /// Crafting Crystal items.
    /// </summary>
    public class AltarIconPlayer : ModPlayer
    {
        private bool altarCraftingEnabled;
        private bool allCraftingStationsEnabled;

        public void EnableAltarCrafting()
        {
            altarCraftingEnabled = true;
        }

        public void EnableAllCraftingStations()
        {
            allCraftingStationsEnabled = true;
        }

        public override void ResetEffects()
        {
            altarCraftingEnabled = false;
            allCraftingStationsEnabled = false;
        }

        public override void PostUpdateMiscEffects()
        {
            ApplyAltarCraftingAccess();
        }

        public override void PostUpdate()
        {
            ApplyAltarCraftingAccess();
        }

        public void ApplyAltarCraftingAccess()
        {
            int altarIconType = ModContent.ItemType<AltarIcon>();
            int craftingCrystalType = ModContent.ItemType<CraftingCrystal>();

            bool hasAltarIcon = altarCraftingEnabled || HasItem(altarIconType);
            bool hasCraftingCrystal = allCraftingStationsEnabled || HasItem(craftingCrystalType);

            if (hasCraftingCrystal)
            {
                for (int i = 0; i < Player.adjTile.Length; i++)
                    Player.adjTile[i] = true;
            }
            else if (hasAltarIcon)
            {
                Player.adjTile[TileID.DemonAltar] = true;
            }
        }

        private bool HasItem(int itemType)
        {
            for (int i = 0; i < Player.inventory.Length; i++)
            {
                if (Player.inventory[i].type == itemType)
                    return true;
            }

            for (int i = 0; i < Player.armor.Length; i++)
            {
                if (Player.armor[i].type == itemType)
                    return true;
            }

            return false;
        }
    }
}
