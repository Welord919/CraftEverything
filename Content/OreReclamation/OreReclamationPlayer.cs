using Terraria.ModLoader;

namespace CraftEverything.Content.OreReclamation
{
    public class OreReclamationPlayer : ModPlayer
    {
        /// <summary>
        /// 0 = No Ore Reclamation accessory.
        /// 1 = Pre-Hardmode Ore Reclamation Charm.
        /// 2 = Hardmode Ore Reclamation Charm.
        /// 3 = Celestial Ore Reclamation Charm.
        /// </summary>
        public int ReclamationTier { get; private set; }

        public override void ResetEffects()
        {
            ReclamationTier = 0;
        }

        /// <summary>
        /// Enables the highest available Reclamation tier.
        /// Multiple equipped versions do not stack.
        /// </summary>
        public void EnableReclamationTier(int tier)
        {
            if (tier > ReclamationTier)
                ReclamationTier = tier;
        }
    }
}