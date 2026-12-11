
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CraftEverything.Content.OreReclamation
{
    // ================================================================
    // PRE-HARDMODE ORE RECLAMATION CHARM
    // Unlocked after Eater of Worlds or Brain of Cthulhu.
    // ================================================================

    public class OreReclamationCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;

            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!NPC.downedBoss2)
                return;

            player.GetModPlayer<OreReclamationPlayer>()
                .EnableReclamationTier(1);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationTooltip",
                "Enemies have a chance to drop pre-Hardmode ores."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationBossTooltip",
                "Bosses have a chance to drop pre-Hardmode metal bars."));
            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationTooltip",
                "These accessories will not work in a world that doesn't have the correct bosses defeated to remove cheese."));
        }

        public override void AddRecipes()
        {
            // Corruption recipe.
            Recipe.Create(ModContent.ItemType<OreReclamationCharm>())
                .AddIngredient(ItemID.DemoniteBar, 10)
                .AddIngredient(ItemID.ShadowScale, 5)
                .AddIngredient(ItemID.GoldBar, 10)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.Anvils)
                .AddCondition(
                    Language.GetOrRegister(
                        "Mods.CraftEverything.Conditions.AfterEvilBoss",
                        () => "After defeating Eater of Worlds or Brain of Cthulhu"),
                    () => NPC.downedBoss2)
                .Register();

            // Crimson recipe.
            Recipe.Create(ModContent.ItemType<OreReclamationCharm>())
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(ItemID.TissueSample, 5)
                .AddIngredient(ItemID.GoldBar, 10)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.Anvils)
                .AddCondition(
                    Language.GetOrRegister(
                        "Mods.CraftEverything.Conditions.AfterEvilBoss",
                        () => "After defeating Eater of Worlds or Brain of Cthulhu"),
                    () => NPC.downedBoss2)
                .Register();
        }
    }


    // ================================================================
    // HARDMODE ORE RECLAMATION CHARM
    // Unlocked after Wall of Flesh.
    // Covers enemies through Plantera.
    // ================================================================

    public class HardmodeOreReclamationCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;

            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 12);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!Main.hardMode)
                return;

            player.GetModPlayer<OreReclamationPlayer>()
                .EnableReclamationTier(2);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationTooltip",
                "Enemies have a chance to drop pre-Hardmode and Hardmode ores."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationBossTooltip",
                "Bosses have a chance to drop metal bars from unlocked ore tiers."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationAltarTooltip",
                "With Respect Ore Progression enabled in Config, Hardmode ore drops require broken Demon Altars"));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationChlorophyteTooltip",
                "Chlorophyte Ore and Bars can only drop after defeating Plantera."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationConfigTooltip",
                "Disabling Respect Ore Progression removes these world progression restrictions."));
        }

        public override void AddRecipes()
        {
            // Cobalt world recipe.
            Recipe.Create(ModContent.ItemType<HardmodeOreReclamationCharm>())
                .AddIngredient(
                    ModContent.ItemType<OreReclamationCharm>(), 1)
                .AddIngredient(ItemID.CobaltBar, 15)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(
                    Language.GetOrRegister(
                        "Mods.CraftEverything.Conditions.AfterWallOfFlesh",
                        () => "After entering Hardmode"),
                    () => Main.hardMode)
                .Register();

            // Palladium world recipe.
            Recipe.Create(ModContent.ItemType<HardmodeOreReclamationCharm>())
                .AddIngredient(
                    ModContent.ItemType<OreReclamationCharm>(), 1)
                .AddIngredient(ItemID.PalladiumBar, 15)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(
                    Language.GetOrRegister(
                        "Mods.CraftEverything.Conditions.AfterWallOfFlesh",
                        () => "After entering Hardmode"),
                    () => Main.hardMode)
                .Register();
        }
    }


    // ================================================================
    // CELESTIAL ORE RECLAMATION CHARM
    // Unlocked after Plantera.
    // Covers every enemy tier, including Lunar Pillar enemies.
    // ================================================================

    public class CelestialOreReclamationCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;

            Item.accessory = true;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(gold: 25);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!NPC.downedPlantBoss)
                return;

            player.GetModPlayer<OreReclamationPlayer>()
                .EnableReclamationTier(3);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationTooltip",
                "Enemies have a chance to drop ores from every progression tier."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationBossTooltip",
                "Bosses have a chance to drop metal bars from every progression tier."));

            tooltips.Add(new TooltipLine(
                Mod,
                "OreReclamationLunarTooltip",
                "Lunar Pillar enemies have a 25% chance to drop 1-2 matching Fragments. After three pillars are defeated, the reward can instead be Luminite Ore."));
        }

        public override void AddRecipes()
        {
            Recipe.Create(ModContent.ItemType<CelestialOreReclamationCharm>())
                .AddIngredient(
                    ModContent.ItemType<HardmodeOreReclamationCharm>(), 1)
                .AddIngredient(ItemID.ChlorophyteBar, 20)
                .AddIngredient(ItemID.Ectoplasm, 15)
                .AddIngredient(ItemID.LifeFruit, 5)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(
                    Language.GetOrRegister(
                        "Mods.CraftEverything.Conditions.AfterPlantera",
                        () => "After defeating Plantera"),
                    () => NPC.downedPlantBoss)
                .Register();
        }
    }
}
