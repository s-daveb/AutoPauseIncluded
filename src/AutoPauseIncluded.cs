using System;
using System.Reflection;
using HarmonyLib;
using KMod;
using Ony.OxygenNotIncluded.Lib;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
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
			Engine.Start();
			var host = new GameObject("AutoPauseIncluded");
			UnityEngine.Object.DontDestroyOnLoad(host);
			host.AddComponent<PauseManager>();
		}
	}
}
