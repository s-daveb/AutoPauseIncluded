using System.Collections.Generic;
using HarmonyLib;
using PeterHan.PLib.Options;
using UnityEngine.Events;

namespace OxygenNotIncluded.Mods.AutoPauseIncluded
{
	/// <summary>
	/// Adds an "AutoPause Settings" button to the game's built-in pause menu
	/// (the Escape screen) that opens the mod's options dialog in-game.
	/// </summary>
	[HarmonyPatch(typeof(PauseScreen), "ConfigureButtonInfos")]
	public static class PauseScreen_ConfigureButtonInfos_Patch
	{
		private static readonly KButtonMenu.ButtonInfo SettingsButton =
			new KButtonMenu.ButtonInfo("AutoPause Settings", Action.NumActions,
				new UnityAction(OpenSettings));

		private static void OpenSettings()
		{
			if (PauseScreen.Instance != null)
			{
				PauseScreen.Instance.Show(false);
			}
			var speed = SpeedControlScreen.Instance;
			if (speed != null && !speed.IsPaused)
			{
				speed.Pause(false, false);
			}
			POptions.ShowDialog(typeof(AutoPauseOptions));
		}

		private static void Postfix(ref IList<KButtonMenu.ButtonInfo> ___buttons)
		{
			if (___buttons == null)
			{
				return;
			}
			var list = new List<KButtonMenu.ButtonInfo>(___buttons);
			SettingsButton.isEnabled = true;
			// Insert just before the built-in Options button when present.
			int index = list.Count;
			string optionsText = (string)STRINGS.UI.FRONTEND.PAUSE_SCREEN.OPTIONS;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].text == optionsText)
				{
					index = i;
					break;
				}
			}
			list.Insert(index, SettingsButton);
			___buttons = list;
		}
	}
}
