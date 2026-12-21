using PeterHan.PLib.Actions;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using PeterHan.PLib.PatchManager;
using UnityEngine;

namespace OxygenNotIncluded.Mods.AutoPauseIncluded
{
	/// <summary>
	/// Handles the in-game toggle action that disables the autopause feature.
	/// This keeps the mod's settings editable without opening the mod settings dialog.
	/// </summary>
	public sealed class AutoPauseActionHandler : IInputHandler
	{
		/// <summary>
		/// The registered toggle action; created in OnLoad after PUtil.InitLibrary().
		/// </summary>
		internal static PAction ToggleAction;

		/// <summary>
		/// Registers the input handler for the toggle action.
		/// </summary>
		[PLibMethod(RunAt.AfterLayerableLoad)]
		internal static void AddInputHandler()
		{
			KInputHandler.Add(Global.GetInputManager().GetDefaultController(),
				new AutoPauseActionHandler(), 512);
		}

		public string handlerName => "Disable Autopause";

		public KInputHandler inputHandler { get; set; }

		/// <summary>
		/// Fired when a key is pressed.
		/// </summary>
		/// <param name="e">The event that occurred.</param>
		public void OnKeyDown(KButtonEvent e)
		{
			if (ToggleAction == null)
			{
				return;
			}
			if (e.TryConsume(ToggleAction.GetKAction()))
			{
				Toggle();
			}
		}

		/// <summary>
		/// Toggles AutoPauseEnabled and persists the settings.
		/// </summary>
		private void Toggle()
		{
			var settings = POptions.ReadSettings<AutoPauseOptions>();
			if (settings == null)
			{
				return;
			}
			settings.AutoPauseEnabled = !settings.AutoPauseEnabled;
			POptions.WriteSettings(settings);
		}
	}
}
