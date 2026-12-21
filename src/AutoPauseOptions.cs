using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace OxygenNotIncluded.Mods.AutoPauseIncluded
{
	[JsonObject(MemberSerialization.OptIn)]
	public class AutoPauseOptions
	{
		[Option("Full Game Pause", "Off: pause the simulation when the window loses focus and resume when it regains focus. On: use the game's own pause when the window loses focus; you resume by clicking.")]
		[JsonProperty]
		public bool FullGamePause { get; set; }

		[Option("Enable Autopause", "Off: the mod's focus-loss pause is disabled, including the game's own pause with Full Game Pause on. On: enable the autopause feature.")]
		[JsonProperty]
		public bool AutoPauseEnabled { get; set; }

		public AutoPauseOptions()
		{
			FullGamePause = false;
			AutoPauseEnabled = true;
		}
	}
}
