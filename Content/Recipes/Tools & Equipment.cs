
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds vanilla-material recipes for utility tools, equipment,
    /// bait upgrades, and explosives.
    /// Existing recipes are preserved.
    /// </summary>
    public class ToolsAndEquipment : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // TELEPORTATION AND EXPLORATION TOOLS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.RodofDiscord, TileID.LunarCraftingStation,
                (ItemID.HallowedBar, 20),
                (ItemID.CrystalShard, 40),
                (ItemID.SoulofLight, 20),
                (ItemID.SoulofNight, 20),
                (ItemID.Ectoplasm, 15),
                (ItemID.LunarBar, 5));

            RecipeHelper.Add(ItemID.MagicConch, TileID.Anvils,
                (ItemID.Seashell, 10),
                (ItemID.Coral, 20),
                (ItemID.SandBlock, 100),
                (ItemID.GoldBar, 8),
                (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.DemonConch, TileID.Anvils,
                (ItemID.LavaBucket, 1),
                (ItemID.HellstoneBar, 20),
                (ItemID.Obsidian, 30),
                (ItemID.Fireblossom, 5),
                (ItemID.SoulofNight, 5));

            RecipeHelper.Add(ItemID.CordageGuide, TileID.WorkBenches,
                (ItemID.Vine, 25),
                (ItemID.Rope, 50),
                (ItemID.JungleSpores, 10),
                (ItemID.Wood, 15));

            // ------------------------------------------------------------
            // BOTTOMLESS BUCKETS AND SPONGE
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.BottomlessBucket, TileID.Anvils,
                (ItemID.WaterBucket, 10),
                (ItemID.Coral, 50),
                (ItemID.Seashell, 20),
                (ItemID.CrystalShard, 20),
                (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.BottomlessHoneyBucket, TileID.Anvils,
                (ItemID.HoneyBucket, 10),
                (ItemID.HoneyBlock, 50),
                (ItemID.BeeWax, 20),
                (ItemID.HoneyComb, 5),
                (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.BottomlessLavaBucket, TileID.Anvils,
                (ItemID.LavaBucket, 10),
                (ItemID.HellstoneBar, 30),
                (ItemID.Obsidian, 50),
                (ItemID.Fireblossom, 10),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.SuperAbsorbantSponge, TileID.LunarCraftingStation,
                (ItemID.BottledWater, 50),
                (ItemID.BottomlessBucket, 1),
                (ItemID.LunarBar, 10),
                (ItemID.Ectoplasm, 15),
                (ItemID.CrystalShard, 50));

            // ------------------------------------------------------------
            // HOOKS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.WormHook, TileID.Anvils,
                (ItemID.Hook, 1),
                (ItemID.DemoniteBar, 20),
                (ItemID.ShadowScale, 10),
                (ItemID.RottenChunk, 20),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.TendonHook, TileID.Anvils,
                (ItemID.Hook, 1),
                (ItemID.CrimtaneBar, 20),
                (ItemID.TissueSample, 10),
                (ItemID.Vertebrae, 20),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.IlluminantHook, TileID.Anvils,
                (ItemID.Hook, 1),
                (ItemID.HallowedBar, 20),
                (ItemID.CrystalShard, 30),
                (ItemID.SoulofLight, 12),
                (ItemID.Ectoplasm, 8));

            // ------------------------------------------------------------
            // FISHING BAIT UPGRADE CHAIN
            // ------------------------------------------------------------

            // 3 Apprentice Bait -> 1 Journeyman Bait.
            RecipeHelper.Add(ItemID.JourneymanBait, -1, true,
                (ItemID.ApprenticeBait, 3));

            // 3 Journeyman Bait -> 1 Master Bait.
            RecipeHelper.Add(ItemID.MasterBait, -1, true,
                (ItemID.JourneymanBait, 3));

            // ------------------------------------------------------------
            // EXPLOSIVE UPGRADE CHAIN
            // ------------------------------------------------------------

            // 10 Grenades -> 1 Bomb.
            RecipeHelper.Add(ItemID.Bomb, -1, true,
                (ItemID.Grenade, 10));

            // 10 Bombs -> 1 Dynamite.
            RecipeHelper.Add(ItemID.Dynamite, -1, true,
                (ItemID.Bomb, 10));
        }
    }
}
