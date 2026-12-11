using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CraftEverything.Common.Players;

namespace CraftEverything.Content.Items
{
    /// <summary>
    /// Portable Demon/Crimson Altar crafting access.
    /// The associated ModPlayer supplies the station flag while this item is
    /// present in the player's normal inventory or equipped accessories.
    /// </summary>
    public class AltarIcon : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.accessory = true;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Red;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<AltarIconPlayer>()
                .EnableAltarCrafting();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WallofFleshTrophy, 1)
                .AddIngredient(ItemID.TissueSample, 25)
                .AddIngredient(ItemID.ShadowScale, 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
