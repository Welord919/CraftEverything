
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;

namespace CraftEverything.Content.Recipes
{
    /// <summary>
    /// Adds vanilla-material recipes for weapons.
    /// All recipes use the shared RecipeHelper.
    /// </summary>
    public class Weapons : ModSystem
    {
        public override void AddRecipes()
        {
            // ------------------------------------------------------------
            // MELEE WEAPONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.EnchantedSword, TileID.Anvils,
                (ItemID.GoldBar, 12), (ItemID.Diamond, 5), (ItemID.FallenStar, 8));

            RecipeHelper.Add(ItemID.IceSickle, TileID.Anvils,
                (ItemID.IceBlock, 30), (ItemID.SoulofLight, 12), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.Frostbrand, TileID.MythrilAnvil,
                (ItemID.FrostCore, 2), (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 15));

            RecipeHelper.Add(ItemID.BeamSword, TileID.MythrilAnvil,
                (ItemID.MeteoriteBar, 18), (ItemID.HallowedBar, 8), (ItemID.SoulofLight, 8));

            RecipeHelper.Add(ItemID.Bladetongue, TileID.Anvils,
                (ItemID.Ichor, 15), (ItemID.CrimtaneBar, 12), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.DeathSickle, TileID.MythrilAnvil,
                (ItemID.BrokenHeroSword, 1), (ItemID.SoulofFright, 12), (ItemID.SoulofNight, 12));

            RecipeHelper.Add(ItemID.StarWrath, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 18), (ItemID.FragmentSolar, 12),
                (ItemID.FragmentStardust, 12), (ItemID.FallenStar, 20));

            // Sergeant United Shield uses the ItemID BouncingShield.
            RecipeHelper.Add(ItemID.BouncingShield, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 16), (ItemID.FallenStar, 10), (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.PaladinsHammer, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 18), (ItemID.Ectoplasm, 8), (ItemID.PaladinsShield, 1));

            RecipeHelper.Add(ItemID.BeeKeeper, TileID.Anvils,
                (ItemID.BeeWax, 12), (ItemID.Stinger, 8), (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.Starfury, TileID.Anvils,
                (ItemID.GoldBar, 10), (ItemID.FallenStar, 12), (ItemID.SilverBar, 8));

            RecipeHelper.Add(ItemID.TentacleSpike, TileID.Anvils,
                (ItemID.ShadowScale, 8), (ItemID.DemoniteBar, 10), (ItemID.RottenChunk, 5));

            RecipeHelper.Add(ItemID.FlyingKnife, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 15), (ItemID.SoulofLight, 8));

            RecipeHelper.Add(ItemID.ChainGuillotines, TileID.Anvils,
                (ItemID.Chain, 25), (ItemID.SoulofNight, 12), (ItemID.IronBar, 10));

            RecipeHelper.Add(ItemID.KOCannon, TileID.Anvils,
                (ItemID.LeadBar, 18), (ItemID.SoulofNight, 15), (ItemID.RottenChunk, 10));

            RecipeHelper.Add(ItemID.Anchor, TileID.Anvils,
                (ItemID.IronBar, 15), (ItemID.Chain, 12), (ItemID.SharkFin, 3));

            RecipeHelper.Add(ItemID.FetidBaghnakhs, TileID.Anvils,
                (ItemID.CrimtaneBar, 15), (ItemID.Ichor, 12), (ItemID.SoulofNight, 12));

            RecipeHelper.Add(ItemID.LucyTheAxe, TileID.Anvils,
                (ItemID.Wood, 30), (ItemID.IronBar, 8), (ItemID.GoldBar, 4));

            RecipeHelper.Add(ItemID.Muramasa, TileID.Anvils,
                (ItemID.GoldBar, 12), (ItemID.Bone, 15), (ItemID.ShadowScale, 8));

            RecipeHelper.Add(ItemID.Katana, TileID.Anvils,
                (ItemID.IronBar, 12), (ItemID.Silk, 5), (ItemID.Wood, 10));

            RecipeHelper.Add(ItemID.IceBlade, TileID.Anvils,
                (ItemID.IceBlock, 25), (ItemID.GoldBar, 8), (ItemID.FallenStar, 3));

            RecipeHelper.Add(ItemID.BoneSword, TileID.Anvils,
                (ItemID.Bone, 25), (ItemID.IronBar, 8), (ItemID.Cobweb, 10));

            RecipeHelper.Add(ItemID.Terrarian, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 25), (ItemID.FragmentSolar, 15),
                (ItemID.FragmentVortex, 15), (ItemID.FragmentNebula, 15),
                (ItemID.FragmentStardust, 15));

            RecipeHelper.Add(ItemID.Meowmere, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 20), (ItemID.FragmentSolar, 10),
                (ItemID.FragmentStardust, 10), (ItemID.GoldCoin, 10));

            // Additional Moon Lord drop.
            RecipeHelper.Add(ItemID.Celeb2, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 20),
                (ItemID.FragmentSolar, 10),
                (ItemID.FragmentVortex, 10),
                (ItemID.FragmentNebula, 10),
                (ItemID.FragmentStardust, 10));

            RecipeHelper.Add(ItemID.Terragrim, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 15), (ItemID.CrystalShard, 20),
                (ItemID.SoulofLight, 10), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.Arkhalis, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 15), (ItemID.CrystalShard, 20),
                (ItemID.SoulofLight, 10), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.DD2SquireDemonSword, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.Obsidian, 20), (ItemID.Ectoplasm, 5));

            // Old One's Army weapons.
            RecipeHelper.Add(ItemID.MonkStaffT1, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 8), (ItemID.SharkFin, 5));

            RecipeHelper.Add(ItemID.MonkStaffT2, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 8), (ItemID.Bone, 25));

            RecipeHelper.Add(ItemID.DD2SquireBetsySword, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 18), (ItemID.Ectoplasm, 10), (ItemID.HallowedBar, 12));

            RecipeHelper.Add(ItemID.MonkStaffT3, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 18), (ItemID.Ectoplasm, 10), (ItemID.SoulofMight, 10));

            RecipeHelper.Add(ItemID.ShadowJoustingLance, TileID.Anvils,
                (ItemID.ShadowScale, 15), (ItemID.HellstoneBar, 12), (ItemID.SoulofNight, 8));

            // Wall of Flesh drop weapons.  These are hardmode unlocks and
            // therefore use the hardmode anvil rather than a normal anvil.
            RecipeHelper.Add(ItemID.BreakerBlade, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 12),
                (ItemID.HellstoneBar, 8),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.LaserRifle, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 12),
                (ItemID.CrystalShard, 15),
                (ItemID.SoulofLight, 8));

            RecipeHelper.Add(ItemID.ClockworkAssaultRifle, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 12),
                (ItemID.IllegalGunParts, 1),
                (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.Pwnhammer, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 15),
                (ItemID.HellstoneBar, 10),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.TheHorsemansBlade, TileID.MythrilAnvil,
                (ItemID.SpookyWood, 60), (ItemID.Pumpkin, 25), (ItemID.Ectoplasm, 12));

            RecipeHelper.Add(ItemID.Seedler, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 18), (ItemID.JungleSpores, 20), (ItemID.Vine, 5));

            RecipeHelper.Add(ItemID.Picksaw, TileID.MythrilAnvil,
                (ItemID.ChlorophyteBar, 18), (ItemID.HallowedBar, 12), (ItemID.SoulofMight, 10));

            RecipeHelper.Add(ItemID.ChainKnife, TileID.Anvils,
                (ItemID.Chain, 20), (ItemID.IronBar, 10), (ItemID.ThrowingKnife, 30));

            RecipeHelper.Add(ItemID.BladedGlove, TileID.Anvils,
                (ItemID.Leather, 8), (ItemID.IronBar, 8), (ItemID.ThrowingKnife, 20));

            // Register an additional recipe even if another recipe exists.
            RecipeHelper.Add(ItemID.PiercingStarlight, TileID.MythrilAnvil, true,
                (ItemID.HallowedBar, 16), (ItemID.PixieDust, 20), (ItemID.UnicornHorn, 5));

            RecipeHelper.Add(ItemID.Spear, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Wood, 15), (ItemID.StoneBlock, 20));

            RecipeHelper.Add(ItemID.Trident, TileID.Anvils,
                (ItemID.IronBar, 10), (ItemID.Coral, 10), (ItemID.SharkFin, 2));

            RecipeHelper.Add(ItemID.WoodenBoomerang, TileID.WorkBenches,
                (ItemID.Wood, 25), (ItemID.FallenStar, 3));

            RecipeHelper.Add(ItemID.IceBoomerang, TileID.Anvils,
                (ItemID.IceBlock, 25), (ItemID.GoldBar, 6), (ItemID.FallenStar, 3));

            RecipeHelper.Add(ItemID.Trimarang, TileID.WorkBenches, true,
                (ItemID.WoodenBoomerang, 1), (ItemID.IceBoomerang, 1), (ItemID.Shroomerang, 1));

            RecipeHelper.Add(ItemID.EnchantedBoomerang, TileID.Anvils,
                (ItemID.GoldBar, 8), (ItemID.FallenStar, 5), (ItemID.Ruby, 2));

            RecipeHelper.Add(ItemID.Shroomerang, TileID.Anvils,
                (ItemID.Mushroom, 25), (ItemID.GlowingMushroom, 15), (ItemID.Wood, 20));

            RecipeHelper.Add(ItemID.FruitcakeChakram, TileID.Anvils,
                (ItemID.SnowBlock, 30), (ItemID.Shiverthorn, 5), (ItemID.GoldBar, 8));

            RecipeHelper.Add(ItemID.Bananarang, TileID.Anvils,
                (ItemID.GoldBar, 15), (ItemID.SoulofMight, 8), (ItemID.Banana, 5));

            RecipeHelper.Add(ItemID.PossessedHatchet, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 8), (ItemID.SoulofFright, 8));

            RecipeHelper.Add(ItemID.DarkLance, TileID.Anvils,
                (ItemID.DemoniteBar, 12), (ItemID.ShadowScale, 8), (ItemID.Obsidian, 10));

            // Yoyos and other melee weapons.
            RecipeHelper.Add(ItemID.Amarok, TileID.Anvils,
                (ItemID.FrostCore, 1), (ItemID.HallowedBar, 8), (ItemID.IceBlock, 30));

            RecipeHelper.Add(ItemID.HelFire, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.SoulofNight, 10), (ItemID.Obsidian, 15));

            RecipeHelper.Add(ItemID.Yelets, TileID.Anvils,
                (ItemID.ChlorophyteBar, 12), (ItemID.JungleSpores, 20), (ItemID.Vine, 5));

            RecipeHelper.Add(ItemID.Cascade, TileID.Anvils,
                (ItemID.HellstoneBar, 10), (ItemID.Obsidian, 15), (ItemID.Bone, 10));

            RecipeHelper.Add(ItemID.Kraken, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 10), (ItemID.SharkFin, 5));

            // ------------------------------------------------------------
            // RANGED WEAPONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.PulseBow, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.CrystalShard, 20), (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.Uzi, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.IllegalGunParts, 1), (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.Gatligator, TileID.Anvils,
                (ItemID.HallowedBar, 12), (ItemID.IllegalGunParts, 1), (ItemID.SoulofMight, 8));

            RecipeHelper.Add(ItemID.CoinGun, TileID.Anvils,
                (ItemID.GoldCoin, 35), (ItemID.IllegalGunParts, 1), (ItemID.SoulofMight, 10));

            RecipeHelper.Add(ItemID.ChainGun, TileID.Anvils,
                (ItemID.ChlorophyteBar, 18), (ItemID.SoulofFright, 12), (ItemID.MusketBall, 200));

            RecipeHelper.Add(ItemID.SDMG, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 25), (ItemID.FragmentVortex, 15),
                (ItemID.FragmentNebula, 10), (ItemID.IllegalGunParts, 1));

            RecipeHelper.Add(ItemID.Celeb2, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 20), (ItemID.FragmentSolar, 12),
                (ItemID.FragmentVortex, 12), (ItemID.FragmentNebula, 12));

            RecipeHelper.Add(ItemID.TacticalShotgun, TileID.Anvils,
                (ItemID.Shotgun, 1), (ItemID.IllegalGunParts, 1),
                (ItemID.SoulofMight, 10), (ItemID.HallowedBar, 10));

            RecipeHelper.Add(ItemID.Toxikarp, TileID.Anvils,
                (ItemID.CrystalShard, 15), (ItemID.SoulofNight, 10), (ItemID.SharkFin, 5));

            RecipeHelper.Add(ItemID.DD2PhoenixBow, TileID.Anvils, true,
                (ItemID.PhoenixBlaster, 1), (ItemID.Ectoplasm, 10), (ItemID.SoulofMight, 10));

            RecipeHelper.Add(ItemID.DD2BetsyBow, TileID.Anvils, true,
                (ItemID.ShroomiteBar, 15), (ItemID.SoulofFright, 10), (ItemID.Ectoplasm, 5));

            RecipeHelper.Add(ItemID.StakeLauncher, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 8), (ItemID.Stake, 150));

            RecipeHelper.Add(ItemID.ElfMelter, TileID.Anvils,
                (ItemID.HallowedBar, 15), (ItemID.SoulofMight, 10), (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.Tsunami, TileID.Anvils,
                (ItemID.ShroomiteBar, 15), (ItemID.SharkFin, 8), (ItemID.SoulofMight, 10));

            RecipeHelper.Add(ItemID.ShadowFlameBow, TileID.Anvils,
                (ItemID.DemoniteBar, 15), (ItemID.ShadowScale, 10), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.ShadowFlameKnife, TileID.Anvils,
                (ItemID.DemoniteBar, 12), (ItemID.ShadowScale, 8), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.DaedalusStormbow, TileID.Anvils,
                (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 20), (ItemID.SoulofLight, 10));

            RecipeHelper.Add(ItemID.Handgun, TileID.Anvils,
                (ItemID.IronBar, 15), (ItemID.Lens, 5), (ItemID.MusketBall, 50));

            RecipeHelper.Add(ItemID.DartRifle, TileID.Anvils,
                (ItemID.DemoniteBar, 15), (ItemID.ShadowScale, 10), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.DartPistol, TileID.Anvils,
                (ItemID.CrimtaneBar, 15), (ItemID.TissueSample, 10), (ItemID.Ichor, 10));

            RecipeHelper.Add(ItemID.IceBow, TileID.Anvils,
                (ItemID.IceBlock, 40), (ItemID.FrostCore, 1), (ItemID.HallowedBar, 8));

            RecipeHelper.Add(ItemID.Blowpipe, TileID.Anvils,
                (ItemID.Wood, 25), (ItemID.IronBar, 6), (ItemID.Stinger, 8));

            RecipeHelper.Add(ItemID.FlareGun, TileID.Anvils,
                (ItemID.IronBar, 8), (ItemID.Lens, 3), (ItemID.Torch, 20));

            RecipeHelper.Add(ItemID.BeeGun, TileID.Anvils,
                (ItemID.BeeWax, 12), (ItemID.Stinger, 8), (ItemID.HoneyBlock, 20));

            RecipeHelper.Add(ItemID.PiranhaGun, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.SharkFin, 5), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.WaspGun, TileID.Anvils,
                (ItemID.ChlorophyteBar, 12), (ItemID.Stinger, 20), (ItemID.JungleSpores, 20));

            RecipeHelper.Add(ItemID.ZapinatorGray, TileID.Anvils,
                (ItemID.MeteoriteBar, 15), (ItemID.FallenStar, 8), (ItemID.Lens, 5));

            RecipeHelper.Add(ItemID.ZapinatorOrange, TileID.Anvils,
                (ItemID.MeteoriteBar, 20), (ItemID.HallowedBar, 8),
                (ItemID.FallenStar, 15), (ItemID.IllegalGunParts, 1));

            // ------------------------------------------------------------
            // MAGIC WEAPONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.LastPrism, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 30), (ItemID.FragmentNebula, 15),
                (ItemID.FragmentStardust, 15), (ItemID.FragmentSolar, 15));

            RecipeHelper.Add(ItemID.SharpTears, TileID.Anvils,
                (ItemID.Ichor, 15), (ItemID.CrystalShard, 15), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.SparkleGuitar, TileID.Anvils,
                (ItemID.HallowedBar, 15), (ItemID.CrystalShard, 20), (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.MedusaHead, TileID.Anvils,
                (ItemID.FossilOre, 15), (ItemID.SoulofLight, 10), (ItemID.HallowedBar, 8));

            RecipeHelper.Add(ItemID.RainbowGun, TileID.Anvils,
                (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 20), (ItemID.SoulofLight, 12));

            RecipeHelper.Add(ItemID.PrincessWeapon, TileID.Anvils,
                (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 15),
                (ItemID.SoulofLight, 8), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.UnholyTrident, TileID.Anvils,
                (ItemID.DemoniteBar, 12), (ItemID.ShadowScale, 8), (ItemID.Obsidian, 10));

            RecipeHelper.Add(ItemID.CrystalSerpent, TileID.Anvils,
                (ItemID.CrystalShard, 20), (ItemID.PearlstoneBlock, 20), (ItemID.SoulofLight, 10));

            RecipeHelper.Add(ItemID.NimbusRod, TileID.Anvils,
                (ItemID.RainCloud, 20), (ItemID.SoulofLight, 12), (ItemID.CrystalShard, 10));

            RecipeHelper.Add(ItemID.PoisonStaff, TileID.Anvils,
                (ItemID.ChlorophyteBar, 12), (ItemID.Stinger, 20), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.ShadowbeamStaff, TileID.Anvils,
                (ItemID.Ectoplasm, 12), (ItemID.Bone, 25), (ItemID.SoulofFright, 10));

            RecipeHelper.Add(ItemID.InfernoFork, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.Ectoplasm, 10), (ItemID.SoulofFright, 10));

            RecipeHelper.Add(ItemID.SpectreStaff, TileID.Anvils,
                (ItemID.SpectreBar, 12), (ItemID.CrystalShard, 20), (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.FlowerofFrost, TileID.Anvils,
                (ItemID.IceBlock, 30), (ItemID.FrostCore, 2), (ItemID.SoulofLight, 10));

            RecipeHelper.Add(ItemID.FlowerofFire, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.Obsidian, 20), (ItemID.Ruby, 3));

            RecipeHelper.Add(ItemID.FrostStaff, TileID.Anvils,
                (ItemID.FrostCore, 2), (ItemID.HallowedBar, 8), (ItemID.IceBlock, 30));

            RecipeHelper.Add(ItemID.LunarFlareBook, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 18), (ItemID.FragmentNebula, 12),
                (ItemID.FragmentStardust, 12), (ItemID.FallenStar, 10));

            RecipeHelper.Add(ItemID.ThunderStaff, TileID.Anvils,
                (ItemID.GoldBar, 10), (ItemID.Cloud, 20), (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.Vilethorn, TileID.Anvils,
                (ItemID.DemoniteBar, 10), (ItemID.ShadowScale, 8), (ItemID.RottenChunk, 8));

            RecipeHelper.Add(ItemID.NettleBurst, TileID.Anvils,
                (ItemID.ChlorophyteBar, 12), (ItemID.JungleSpores, 20), (ItemID.Vine, 5));

            RecipeHelper.Add(ItemID.StaffofEarth, TileID.Anvils,
                (ItemID.ChlorophyteBar, 15), (ItemID.Ectoplasm, 10), (ItemID.StoneBlock, 100));

            RecipeHelper.Add(ItemID.ApprenticeStaffT3, TileID.Anvils,
                (ItemID.HallowedBar, 15), (ItemID.Ectoplasm, 12), (ItemID.SoulofMight, 10));

            // Magic Dagger is a hardmode magic weapon.  Keep this explicit:
            // it must not fall back to the normal-anvil recipe used by older
            // builds of this mod.
            RecipeHelper.Add(ItemID.MagicDagger, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 12),
                (ItemID.CrystalShard, 20),
                (ItemID.SoulofLight, 8),
                (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.WandofSparking, TileID.Anvils,
                (ItemID.Wood, 15), (ItemID.Torch, 10), (ItemID.FallenStar, 2));

            RecipeHelper.Add(ItemID.RazorbladeTyphoon, TileID.Anvils,
                (ItemID.SharkFin, 8), (ItemID.Ectoplasm, 12), (ItemID.SoulofMight, 10));

            // The Bubble Gun is a late-game Duke Fishron reward, so its
            // recipe is expensive and locked by the boss progression check.
            RecipeHelper.Add(ItemID.BubbleGun, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 20), (ItemID.CrystalShard, 25),
                (ItemID.SoulofMight, 12), (ItemID.FishronWings, 1));

            RecipeHelper.Add(ItemID.BlizzardStaff, TileID.Anvils,
                (ItemID.FrostCore, 2), (ItemID.IceBlock, 40), (ItemID.SoulofLight, 10));

            RecipeHelper.Add(ItemID.Razorpine, TileID.Anvils,
                (ItemID.SpookyWood, 40), (ItemID.Ectoplasm, 10), (ItemID.SoulofFright, 10));

            RecipeHelper.Add(ItemID.BatScepter, TileID.Anvils,
                (ItemID.Ectoplasm, 12), (ItemID.SoulofFright, 10), (ItemID.Bone, 20));

            RecipeHelper.Add(ItemID.LaserMachinegun, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 18), (ItemID.FragmentVortex, 12), (ItemID.FragmentNebula, 8));

            RecipeHelper.Add(ItemID.ChargedBlasterCannon, TileID.Anvils,
                (ItemID.ChlorophyteBar, 18), (ItemID.HallowedBar, 12), (ItemID.SoulofMight, 12));

            RecipeHelper.Add(ItemID.SoulDrain, TileID.Anvils,
                (ItemID.CrimtaneBar, 12), (ItemID.Ichor, 15), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.ShadowFlameHexDoll, TileID.Anvils,
                (ItemID.DemoniteBar, 12), (ItemID.ShadowScale, 8), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.MagicMissile, TileID.Anvils,
                (ItemID.GoldBar, 12), (ItemID.FallenStar, 8), (ItemID.Diamond, 2));

            RecipeHelper.Add(ItemID.WaterBolt, TileID.Anvils,
                (ItemID.Book, 1), (ItemID.WaterBucket, 1), (ItemID.Sapphire, 5));

            RecipeHelper.Add(ItemID.AquaScepter, TileID.Anvils,
                (ItemID.GoldBar, 12), (ItemID.Sapphire, 5), (ItemID.WaterBucket, 1));

            RecipeHelper.Add(ItemID.BlueMoon, TileID.Anvils,
                (ItemID.GoldBar, 12), (ItemID.Bone, 20), (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.Flamelash, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.Obsidian, 15), (ItemID.Ruby, 3));

            RecipeHelper.Add(ItemID.Sunfury, TileID.Anvils,
                (ItemID.HellstoneBar, 15), (ItemID.Obsidian, 15), (ItemID.Chain, 10));

            // ------------------------------------------------------------
            // SUMMON WEAPONS AND SENTRIES
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.EmpressBlade, TileID.Anvils,
                (ItemID.ChlorophyteBar, 25), (ItemID.Ectoplasm, 12),
                (ItemID.PixieDust, 20), (ItemID.UnicornHorn, 5));

            RecipeHelper.Add(ItemID.SanguineStaff, TileID.Anvils,
                (ItemID.SharkFin, 8), (ItemID.SoulofNight, 12), (ItemID.CrimtaneBar, 10));

            RecipeHelper.Add(ItemID.SlimeStaff, TileID.Anvils,
                (ItemID.Gel, 100), (ItemID.PinkGel, 10), (ItemID.GoldBar, 5));

            RecipeHelper.Add(ItemID.Smolstar, TileID.Anvils,
                (ItemID.PixieDust, 20), (ItemID.HallowedBar, 10), (ItemID.CrystalShard, 12));

            RecipeHelper.Add(ItemID.AbigailsFlower, TileID.Anvils,
                (ItemID.Wood, 25), (ItemID.Deathweed, 3), (ItemID.FallenStar, 5));

            RecipeHelper.Add(ItemID.VampireFrogStaff, TileID.Anvils,
                (ItemID.SharkFin, 3), (ItemID.BottledWater, 1), (ItemID.JungleSpores, 10));

            RecipeHelper.Add(ItemID.DeadlySphereStaff, TileID.Anvils,
                (ItemID.ChlorophyteBar, 12), (ItemID.Ectoplasm, 10), (ItemID.SoulofNight, 8));

            RecipeHelper.Add(ItemID.PirateStaff, TileID.Anvils,
                (ItemID.GoldCoin, 10), (ItemID.GoldBar, 15), (ItemID.SoulofMight, 8));

            // Tome of Infinite Wisdom uses ItemID.BookStaff.
            RecipeHelper.Add(ItemID.BookStaff, TileID.Anvils, true,
                (ItemID.Book, 5), (ItemID.HallowedBar, 12), (ItemID.Ectoplasm, 8));

            // Lunar Portal Staff uses ItemID.MoonlordTurretStaff.
            RecipeHelper.Add(ItemID.MoonlordTurretStaff, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 18), (ItemID.FragmentVortex, 12), (ItemID.FragmentStardust, 12));

            RecipeHelper.Add(ItemID.RainbowCrystalStaff, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 20), (ItemID.FragmentStardust, 15), (ItemID.FragmentNebula, 8));

            RecipeHelper.Add(ItemID.PortalGun, TileID.LunarCraftingStation,
                (ItemID.LunarBar, 10),
                (ItemID.FragmentVortex, 5),
                (ItemID.FragmentNebula, 5),
                (ItemID.FragmentSolar, 5),
                (ItemID.FragmentStardust, 5));

            // ------------------------------------------------------------
            // WHIPS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.FireWhip, TileID.Anvils,
                (ItemID.HellstoneBar, 12), (ItemID.Silk, 10), (ItemID.Obsidian, 10));

            RecipeHelper.Add(ItemID.MaceWhip, TileID.Anvils,
                (ItemID.Chain, 25), (ItemID.HallowedBar, 12), (ItemID.Ectoplasm, 8));

            RecipeHelper.Add(ItemID.ScytheWhip, TileID.Anvils,
                (ItemID.SpookyWood, 45), (ItemID.Ectoplasm, 10), (ItemID.SoulofFright, 8));

            RecipeHelper.Add(ItemID.RainbowWhip, TileID.MythrilAnvil,
                (ItemID.HallowedBar, 20), (ItemID.Ectoplasm, 20),
                (ItemID.PixieDust, 20), (ItemID.SoulofLight, 15),
                (ItemID.UnicornHorn, 8));

            // ------------------------------------------------------------
            // OTHER UNCRAFTABLE DROPS / DUNGEON / MIMIC WEAPONS
            // ------------------------------------------------------------

            RecipeHelper.Add(ItemID.ClingerStaff, TileID.Anvils,
                (ItemID.DemoniteBar, 12), (ItemID.ShadowScale, 8), (ItemID.SoulofNight, 10));

            RecipeHelper.Add(ItemID.CrystalVileShard, TileID.Anvils,
                (ItemID.HallowedBar, 12), (ItemID.CrystalShard, 20), (ItemID.SoulofLight, 10));

            RecipeHelper.Add(ItemID.ScourgeoftheCorruptor, TileID.Anvils,
                (ItemID.DemoniteBar, 18), (ItemID.ShadowScale, 12), (ItemID.SoulofNight, 12));

            RecipeHelper.Add(ItemID.VampireKnives, TileID.Anvils,
                (ItemID.CrimtaneBar, 18), (ItemID.TissueSample, 12), (ItemID.Ichor, 15));

            RecipeHelper.Add(ItemID.StaffoftheFrostHydra, TileID.Anvils,
                (ItemID.FrostCore, 2), (ItemID.HallowedBar, 12), (ItemID.Ectoplasm, 8));

            // Desert Tiger Staff uses ItemID.StormTigerStaff.
            RecipeHelper.Add(ItemID.StormTigerStaff, TileID.Anvils,
                (ItemID.Sandstone, 50), (ItemID.HallowedBar, 12), (ItemID.Ectoplasm, 8));
        }

        public override void PostAddRecipes()
        {
            // Enforce progression and minimum material costs on every recipe
            // for these items, including recipes supplied by other mods.
            RestrictRecipes(
                ItemID.BubbleGun,
                "AfterDukeFishron",
                "After defeating Duke Fishron",
                () => NPC.downedFishron,
                new (int itemType, int amount)[]
                {
                    (ItemID.HallowedBar, 20),
                    (ItemID.CrystalShard, 25),
                    (ItemID.SoulofMight, 12),
                    (ItemID.FishronWings, 1)
                });

            RestrictRecipes(
                ItemID.RainbowWhip,
                "AfterEmpressOfLight",
                "After defeating the Empress of Light",
                () => NPC.downedEmpressOfLight,
                new (int itemType, int amount)[]
                {
                    (ItemID.HallowedBar, 20),
                    (ItemID.Ectoplasm, 20),
                    (ItemID.PixieDust, 20),
                    (ItemID.SoulofLight, 15)
                });

            // Other Duke Fishron weapons should not be craftable before the
            // boss whose drops they normally replace.
            RestrictRecipes(
                ItemID.RazorbladeTyphoon,
                "AfterDukeFishron",
                "After defeating Duke Fishron",
                () => NPC.downedFishron,
                new (int itemType, int amount)[]
                {
                    (ItemID.SharkFin, 15),
                    (ItemID.Ectoplasm, 20),
                    (ItemID.SoulofMight, 12)
                });

            RestrictRecipes(
                ItemID.Tsunami,
                "AfterDukeFishron",
                "After defeating Duke Fishron",
                () => NPC.downedFishron,
                new (int itemType, int amount)[]
                {
                    (ItemID.ShroomiteBar, 20),
                    (ItemID.SharkFin, 12),
                    (ItemID.SoulofMight, 12)
                });

            // Terraprisma is the internal EmpressBlade item ID.
            RestrictRecipes(
                ItemID.EmpressBlade,
                "AfterEmpressOfLight",
                "After defeating the Empress of Light",
                () => NPC.downedEmpressOfLight,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 30),
                    (ItemID.Ectoplasm, 20),
                    (ItemID.PixieDust, 30),
                    (ItemID.UnicornHorn, 10),
                    (ItemID.HallowedBar, 15)
                });

            // Plantera and Golem drop weapons are likewise held until their
            // respective progression milestones.
            RestrictRecipes(
                ItemID.Seedler,
                "AfterPlantera",
                "After defeating Plantera",
                () => NPC.downedPlantBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 25),
                    (ItemID.JungleSpores, 30),
                    (ItemID.Vine, 8)
                });

            RestrictRecipes(
                ItemID.Picksaw,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 25),
                    (ItemID.HallowedBar, 20),
                    (ItemID.SoulofMight, 15)
                });

            RestrictRecipes(
                ItemID.PossessedHatchet,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 20),
                    (ItemID.Ectoplasm, 15),
                    (ItemID.SoulofFright, 12)
                });

            RestrictRecipes(
                ItemID.DD2SquireBetsySword,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 24),
                    (ItemID.Ectoplasm, 15),
                    (ItemID.HallowedBar, 20)
                });

            RestrictRecipes(
                ItemID.DD2BetsyBow,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ShroomiteBar, 20),
                    (ItemID.SoulofFright, 15),
                    (ItemID.Ectoplasm, 12)
                });

            RestrictRecipes(
                ItemID.MonkStaffT3,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.ChlorophyteBar, 24),
                    (ItemID.Ectoplasm, 15),
                    (ItemID.SoulofMight, 15)
                });

            RestrictRecipes(
                ItemID.ApprenticeStaffT3,
                "AfterGolem",
                "After defeating Golem",
                () => NPC.downedGolemBoss,
                new (int itemType, int amount)[]
                {
                    (ItemID.HallowedBar, 20),
                    (ItemID.Ectoplasm, 15),
                    (ItemID.SoulofMight, 15)
                });

            // The in-mod Companion Cube recipe uses early-game materials and
            // contains no Luminite. This still catches any Luminite-based Cube
            // recipe supplied by another mod and gates its crafting/decrafting.
            RestrictLuminiteCompanionCubeRecipes();
        }

        private static void RestrictRecipes(
            int resultType,
            string conditionKey,
            string conditionDescription,
            Func<bool> condition,
            (int itemType, int amount)[] minimumIngredients)
        {
            LocalizedText requirement = Language.GetOrRegister(
                "Mods.CraftEverything.Conditions." + conditionKey,
                () => conditionDescription);

            for (int i = 0; i < Recipe.numRecipes && i < Main.recipe.Length; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe == null || recipe.createItem == null ||
                    recipe.createItem.type != resultType)
                {
                    continue;
                }

                foreach (var ingredient in minimumIngredients)
                    EnsureMinimumIngredient(recipe, ingredient.itemType, ingredient.amount);

                // Use the Hardmode anvil even if an older recipe used a normal anvil.
                recipe.RemoveTile(TileID.Anvils);
                recipe.AddTile(TileID.MythrilAnvil);
                recipe.AddCondition(requirement, condition);
                recipe.AddDecraftCondition(requirement, condition);
            }
        }

        private static void EnsureMinimumIngredient(
            Recipe recipe,
            int itemType,
            int minimumAmount)
        {
            for (int i = 0; i < recipe.requiredItem.Count; i++)
            {
                Item ingredient = recipe.requiredItem[i];

                if (ingredient.type != itemType)
                    continue;

                if (ingredient.stack < minimumAmount)
                    ingredient.stack = minimumAmount;

                return;
            }

            recipe.AddIngredient(itemType, minimumAmount);
        }

        private static bool RecipeHasIngredient(Recipe recipe, int itemType)
        {
            if (recipe == null || recipe.requiredItem == null)
                return false;

            for (int i = 0; i < recipe.requiredItem.Count; i++)
            {
                Item ingredient = recipe.requiredItem[i];
                if (ingredient != null && ingredient.type == itemType)
                    return true;
            }

            return false;
        }

        private static void RestrictLuminiteCompanionCubeRecipes()
        {
            LocalizedText requirement = Language.GetOrRegister(
                "Mods.CraftEverything.Conditions.AfterMoonLord",
                () => "After defeating Moon Lord");

            for (int i = 0; i < Recipe.numRecipes && i < Main.recipe.Length; i++)
            {
                Recipe recipe = Main.recipe[i];

                if (recipe == null || recipe.createItem == null ||
                    recipe.createItem.type != ItemID.CompanionCube)
                {
                    continue;
                }

                // Scan the ingredient list directly instead of using
                // Recipe.ContainsIngredient. Some recipes registered by other
                // mods can contain null ingredient entries during PostAddRecipes.
                // ContainsIngredient dereferences those entries and can crash here.
                bool usesLuminite =
                    RecipeHasIngredient(recipe, ItemID.LunarOre) ||
                    RecipeHasIngredient(recipe, ItemID.LunarBar) ||
                    RecipeHasIngredient(recipe, ItemID.FragmentSolar) ||
                    RecipeHasIngredient(recipe, ItemID.FragmentVortex) ||
                    RecipeHasIngredient(recipe, ItemID.FragmentNebula) ||
                    RecipeHasIngredient(recipe, ItemID.FragmentStardust);

                if (!usesLuminite)
                    continue;

                recipe.AddCondition(requirement, () => NPC.downedMoonlord);
                recipe.AddDecraftCondition(requirement, () => NPC.downedMoonlord);
            }
        }
    }
}
