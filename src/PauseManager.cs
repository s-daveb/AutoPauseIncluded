using UnityEngine;
using PeterHan.PLib.Options;

namespace OxygenNotIncluded.Mods.AutoPauseIncluded
{
	public class PauseManager : MonoBehaviour
	{
		private bool pausedByMod = false;

		public void OnApplicationFocus(bool focus)
		{
			if (focus)
			{
				Resume();
			}
			else
			{
				Pause();
			}
		}

		public void OnApplicationPause(bool pause)
		{
			if (pause)
			{
				Pause();
			}
			else
			{
				Resume();
			}
		}

		public void Pause()
		{
			if (!IsEnabled())
			{
				return;
			}
			if (IsFullGamePause())
			{
				OpenPauseMenu();
				return;
			}
			SpeedControlScreen speed = SpeedControlScreen.Instance;
			if (speed == null || speed.IsPaused)
			{
				return;
			}
			speed.Pause(false, false); // same call as the Space key (SpeedControlScreen.TogglePause)
			pausedByMod = true;
		}

		public void Resume()
		{
			if (!IsEnabled() || IsFullGamePause() || !pausedByMod)
			{
				return; // Full Game Pause: user clicks to resume; mod disabled
			}
			pausedByMod = false;
			SpeedControlScreen speed = SpeedControlScreen.Instance;
			if (speed != null && speed.IsPaused)
			{
				speed.Unpause(false);
			}
		}

		private static void OpenPauseMenu()
		{
			PauseScreen screen = PauseScreen.Instance;
			if (screen != null && !screen.gameObject.activeSelf)
			{
				screen.Show(true); // same call as the Escape key (RootMenu.TogglePauseScreen)
			}
		}

		private static bool IsFullGamePause()
		{
			var settings = POptions.ReadSettings<AutoPauseOptions>();
			return settings != null && settings.FullGamePause;
		}

		private bool IsEnabled()
		{
			var settings = POptions.ReadSettings<AutoPauseOptions>();
			return settings != null && settings.AutoPauseEnabled;
		}
	}
}
