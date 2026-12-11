using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using CraftEverything.Content.Items;

namespace CraftEverything.Common.GlobalNPCs
{
    /// <summary>
    /// Adds the Crafting Crystal to the Demolitionist's shop after Moon Lord.
    /// </summary>
    public class CraftingCrystalGlobalNPC : GlobalNPC
    {
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.Demolitionist)
            {
                shop.Add(
                    new Item(ModContent.ItemType<CraftingCrystal>())
                    {
                        shopCustomPrice = Item.buyPrice(gold: 50)
                    },
                    Condition.DownedMoonLord);
            }
        }
    }
}
