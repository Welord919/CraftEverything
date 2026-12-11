using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace CraftEverything.Content.OreReclamation
{
    public class Config : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(true)]
        public bool RespectOreProgression = true;
    }
}
