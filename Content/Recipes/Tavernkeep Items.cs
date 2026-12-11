
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds crafting recipes for Tavernkeep shop items, sentry weapons,
    /// Defender Medal currency, and Old One's Army armor.
    /// All recipes use the shared RecipeHelper.
    /// </summary>
    public class TavernkeepItems : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // TAVERNKEEP'S COIN-BOUGHT SHOP ITEMS
            // ------------------------------------------------------------

            // Eternia Crystal.
            RecipeHelper.Add(ItemID.DD2ElderCrystal, TileID.Anvils,
                (ItemID.CrystalShard, 10),
                (ItemID.FallenStar, 10),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofFright, 5));

            // Eternia Crystal Stand.
            RecipeHelper.Add(ItemID.DD2ElderCrystalStand, TileID.Anvils,
                (ItemID.StoneBlock, 100),
                (ItemID.IronBar, 20),
                (ItemID.Glass, 10),
                (ItemID.CrystalShard, 5));

            // Defender's Forge.
            RecipeHelper.Add(ItemID.DefendersForge, TileID.MythrilAnvil,
                (ItemID.HellstoneBar, 20),
                (ItemID.HallowedBar, 20),
                (ItemID.Ectoplasm, 10),
                (ItemID.StoneBlock, 50));

            // ------------------------------------------------------------
            // ALE TOSSER AND DEFENDER MEDAL
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.AleThrowingGlove, TileID.Anvils,
                (ItemID.Ale, 5),
                (ItemID.Bone, 25),
                (ItemID.GoldBar, 10),
                (ItemID.Silk, 10));

            RecipeHelper.Add(ItemID.DefenderMedal, TileID.MythrilAnvil,
                (ItemID.GoldBar, 5),
                (ItemID.HallowedBar, 5),
                (ItemID.Ectoplasm, 3));

            // ------------------------------------------------------------
            // TIER 1 SENTRY WEAPONS
            // Available before mechanical bosses.
            // ------------------------------------------------------------

            // Flameburst Rod.
            RecipeHelper.Add(ItemID.DD2FlameburstTowerT1Popper, TileID.Anvils,
                (ItemID.MeteoriteBar, 12),
                (ItemID.GoldBar, 8),
                (ItemID.FallenStar, 8),
                (ItemID.Glass, 10));

            // Ballista Rod.
            RecipeHelper.Add(ItemID.DD2BallistraTowerT1Popper, TileID.Anvils,
                (ItemID.IronBar, 12),
                (ItemID.StoneBlock, 50),
                (ItemID.Chain, 8),
                (ItemID.Bone, 15));

            // Explosive Trap Rod.
            RecipeHelper.Add(ItemID.DD2ExplosiveTrapT1Popper, TileID.Anvils,
                (ItemID.IronBar, 10),
                (ItemID.Bomb, 10),
                (ItemID.Wire, 15),
                (ItemID.StoneBlock, 30));

            // Lightning Aura Rod.
            RecipeHelper.Add(ItemID.DD2LightningAuraT1Popper, TileID.Anvils,
                (ItemID.IronBar, 10),
                (ItemID.GoldBar, 8),
                (ItemID.Wire, 15),
                (ItemID.FallenStar, 5));

            // ------------------------------------------------------------
            // TIER 2 SENTRY WEAPONS
            // Mechanical-boss progression.
            // Each recipe upgrades its tier 1 counterpart.
            // ------------------------------------------------------------

            // Flameburst Cane.
            RecipeHelper.Add(ItemID.DD2FlameburstTowerT2Popper, TileID.MythrilAnvil,
                (ItemID.DD2FlameburstTowerT1Popper, 1),
                (ItemID.HallowedBar, 12),
                (ItemID.SoulofLight, 5),
                (ItemID.SoulofNight, 5));

            // Ballista Cane.
            RecipeHelper.Add(ItemID.DD2BallistraTowerT2Popper, TileID.MythrilAnvil,
                (ItemID.DD2BallistraTowerT1Popper, 1),
                (ItemID.HallowedBar, 12),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofFright, 5));

            // Explosive Trap Cane.
            RecipeHelper.Add(ItemID.DD2ExplosiveTrapT2Popper, TileID.MythrilAnvil,
                (ItemID.DD2ExplosiveTrapT1Popper, 1),
                (ItemID.HallowedBar, 12),
                (ItemID.Bomb, 15),
                (ItemID.SoulofNight, 5));

            // Lightning Aura Cane.
            RecipeHelper.Add(ItemID.DD2LightningAuraT2Popper, TileID.MythrilAnvil,
                (ItemID.DD2LightningAuraT1Popper, 1),
                (ItemID.HallowedBar, 12),
                (ItemID.Wire, 20),
                (ItemID.SoulofLight, 5),
                (ItemID.SoulofNight, 5));

            // ------------------------------------------------------------
            // TIER 3 SENTRY WEAPONS
            // Post-Golem progression.
            // ------------------------------------------------------------

            // Flameburst Staff.
            RecipeHelper.Add(ItemID.DD2FlameburstTowerT3Popper, TileID.MythrilAnvil,
                (ItemID.DD2FlameburstTowerT2Popper, 1),
                (ItemID.ChlorophyteBar, 15),
                (ItemID.Ectoplasm, 10),
                (ItemID.SoulofSight, 8));

            // Ballista Staff.
            RecipeHelper.Add(ItemID.DD2BallistraTowerT3Popper, TileID.MythrilAnvil,
                (ItemID.DD2BallistraTowerT2Popper, 1),
                (ItemID.BeetleHusk, 15),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.Ectoplasm, 10));

            // Explosive Trap Staff.
            RecipeHelper.Add(ItemID.DD2ExplosiveTrapT3Popper, TileID.MythrilAnvil,
                (ItemID.DD2ExplosiveTrapT2Popper, 1),
                (ItemID.ShroomiteBar, 15),
                (ItemID.Ectoplasm, 12),
                (ItemID.SoulofFright, 8));

            // Lightning Aura Staff.
            RecipeHelper.Add(ItemID.DD2LightningAuraT3Popper, TileID.MythrilAnvil,
                (ItemID.DD2LightningAuraT2Popper, 1),
                (ItemID.BeetleHusk, 12),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.Ectoplasm, 10),
                (ItemID.Wire, 20));

            // ------------------------------------------------------------
            // TIER 2 ARMOR
            // Mechanical-boss progression.
            // ------------------------------------------------------------

            // Apprentice set — magic / Flameburst.
            RecipeHelper.Add(ItemID.ApprenticeHat, TileID.Anvils,
                (ItemID.HallowedBar, 10),
                (ItemID.FallenStar, 10),
                (ItemID.PixieDust, 10),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.ApprenticeRobe, TileID.Anvils,
                (ItemID.HallowedBar, 14),
                (ItemID.Silk, 20),
                (ItemID.PixieDust, 15),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.ApprenticeTrousers, TileID.Anvils,
                (ItemID.HallowedBar, 12),
                (ItemID.Silk, 15),
                (ItemID.PixieDust, 10),
                (ItemID.SoulofLight, 5));

            // Squire set — tank / Ballista.
            RecipeHelper.Add(ItemID.SquireGreatHelm, TileID.Anvils,
                (ItemID.HallowedBar, 12),
                (ItemID.Bone, 30),
                (ItemID.SoulofMight, 5));

            RecipeHelper.Add(ItemID.SquirePlating, TileID.Anvils,
                (ItemID.HallowedBar, 16),
                (ItemID.IronBar, 15),
                (ItemID.Bone, 20),
                (ItemID.SoulofMight, 5));

            RecipeHelper.Add(ItemID.SquireGreaves, TileID.Anvils,
                (ItemID.HallowedBar, 12),
                (ItemID.Bone, 25),
                (ItemID.Chain, 5),
                (ItemID.SoulofMight, 5));

            // Huntress set — ranged / Explosive Trap.
            RecipeHelper.Add(ItemID.HuntressWig, TileID.Anvils,
                (ItemID.HallowedBar, 10),
                (ItemID.Silk, 15),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofLight, 5));

            RecipeHelper.Add(ItemID.HuntressJerkin, TileID.Anvils,
                (ItemID.HallowedBar, 14),
                (ItemID.Silk, 25),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofMight, 5));

            RecipeHelper.Add(ItemID.HuntressPants, TileID.Anvils,
                (ItemID.HallowedBar, 12),
                (ItemID.Silk, 20),
                (ItemID.SoulofFright, 5),
                (ItemID.SoulofLight, 5));

            // Monk set — melee speed / Lightning Aura.
            RecipeHelper.Add(ItemID.MonkBrows, TileID.Anvils,
                (ItemID.HallowedBar, 10),
                (ItemID.Bone, 25),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofFright, 5));

            RecipeHelper.Add(ItemID.MonkShirt, TileID.Anvils,
                (ItemID.HallowedBar, 14),
                (ItemID.Silk, 25),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofSight, 5));

            RecipeHelper.Add(ItemID.MonkPants, TileID.Anvils,
                (ItemID.HallowedBar, 12),
                (ItemID.Silk, 20),
                (ItemID.SoulofMight, 5),
                (ItemID.SoulofFright, 5));

            // ------------------------------------------------------------
            // TIER 3 ARMOR
            // Post-Golem progression.
            // Each piece upgrades its corresponding tier 2 piece.
            // ------------------------------------------------------------

            // Valhalla Knight set — upgrades Squire armor.
            RecipeHelper.Add(ItemID.SquireAltHead, TileID.Anvils,
                (ItemID.SquireGreatHelm, 1),
                (ItemID.BeetleHusk, 10),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.LifeFruit, 2));

            RecipeHelper.Add(ItemID.SquireAltShirt, TileID.Anvils,
                (ItemID.SquirePlating, 1),
                (ItemID.BeetleHusk, 15),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.LifeFruit, 3));

            RecipeHelper.Add(ItemID.SquireAltPants, TileID.Anvils,
                (ItemID.SquireGreaves, 1),
                (ItemID.BeetleHusk, 12),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.LifeFruit, 2));

            // Dark Artist set — upgrades Apprentice armor.
            RecipeHelper.Add(ItemID.ApprenticeAltHead, TileID.Anvils,
                (ItemID.ApprenticeHat, 1),
                (ItemID.Ectoplasm, 10),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.SoulofLight, 8));

            RecipeHelper.Add(ItemID.ApprenticeAltShirt, TileID.Anvils,
                (ItemID.ApprenticeRobe, 1),
                (ItemID.Ectoplasm, 15),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.Silk, 15));

            RecipeHelper.Add(ItemID.ApprenticeAltPants, TileID.Anvils,
                (ItemID.ApprenticeTrousers, 1),
                (ItemID.Ectoplasm, 10),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.Silk, 10));

            // Red Riding set — upgrades Huntress armor.
            RecipeHelper.Add(ItemID.HuntressAltHead, TileID.Anvils,
                (ItemID.HuntressWig, 1),
                (ItemID.ShroomiteBar, 10),
                (ItemID.Ectoplasm, 8),
                (ItemID.SoulofFright, 8));

            RecipeHelper.Add(ItemID.HuntressAltShirt, TileID.Anvils,
                (ItemID.HuntressJerkin, 1),
                (ItemID.ShroomiteBar, 15),
                (ItemID.Ectoplasm, 10),
                (ItemID.Silk, 20));

            RecipeHelper.Add(ItemID.HuntressAltPants, TileID.Anvils,
                (ItemID.HuntressPants, 1),
                (ItemID.ShroomiteBar, 12),
                (ItemID.Ectoplasm, 8),
                (ItemID.Silk, 15));

            // Shinobi Infiltrator set — upgrades Monk armor.
            RecipeHelper.Add(ItemID.MonkAltHead, TileID.Anvils,
                (ItemID.MonkBrows, 1),
                (ItemID.BeetleHusk, 10),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.MonkAltShirt, TileID.Anvils,
                (ItemID.MonkShirt, 1),
                (ItemID.BeetleHusk, 15),
                (ItemID.ChlorophyteBar, 12),
                (ItemID.Silk, 15));

            RecipeHelper.Add(ItemID.MonkAltPants, TileID.Anvils,
                (ItemID.MonkPants, 1),
                (ItemID.BeetleHusk, 12),
                (ItemID.ChlorophyteBar, 10),
                (ItemID.Silk, 10));
        }
    }
}
