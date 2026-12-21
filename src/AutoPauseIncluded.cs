using System;
using System.Reflection;
using HarmonyLib;
using KMod;
using Ony.OxygenNotIncluded.Lib;
using PeterHan.PLib.Actions;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using PeterHan.PLib.PatchManager;
using UnityEngine;

namespace OxygenNotIncluded.Mods.AutoPauseIncluded
{
	public class Engine : StartUp<Engine, TranslationMod> { }
	public class AutoPauseMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			base.OnLoad(harmony);
			PUtil.InitLibrary();
			new POptions().RegisterOptions(this, typeof(AutoPauseOptions));
			AutoPauseActionHandler.ToggleAction = new PActionManager().CreateAction(
				"AutoPauseIncluded.AutoPauseToggle",
				"Disable Autopause",
				new PKeyBinding(KKeyCode.Q, Modifier.Shift));
			new PPatchManager(harmony).RegisterPatchClass(typeof(AutoPauseActionHandler));
			Engine.Start();
			var host = new GameObject("AutoPauseIncluded");
			UnityEngine.Object.DontDestroyOnLoad(host);
			host.AddComponent<PauseManager>();
		}
	}
}
