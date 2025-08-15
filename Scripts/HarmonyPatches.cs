using HarmonyLib;
using FearMyGlimmer;
using XRL.Core;
using XRL.World;
using System;
using XRL;

namespace FearMyGlimmer.HarmonyPatches
{
	[HarmonyPatch(typeof(XRL.PsychicHunterSystem))]
	public class PsychicHunterSystemPatch
	{
		[HarmonyPrefix]
        [HarmonyPatch("PlaceHunter")]
		public static void PlaceHunter(
			Zone Zone,
			XRL.World.GameObject Hunter,
			Cell Cell,
			bool TeleportSwirl,
			string TeleportColor
		)
		{
			Hunter.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
		}

		[HarmonyPrefix]
        [HarmonyPatch("CheckPsychicHunters")]
		public static bool CheckPsychicHunters(Zone Z)
		{
			int glimmer = The.Player.GetPsychicGlimmer();
			FearMyGlimmer.Parts.FearMyGlimmerPart playerFearMyGlimmer = (FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart");
			if (playerFearMyGlimmer == null || playerFearMyGlimmer.fear < 1 || glimmer < 1)
				return (true);
			int chance = (int)((double)(glimmer - playerFearMyGlimmer.fear) / (double)glimmer * 100);
			if (chance < 1)
				chance = 1;
			if (chance.ChanceIn(100))
			{
				XRL.Messages.MessageQueue.AddPlayerMessage("POSSIBLE INVASION::::::::::::::::::::");
				return (true);
			}
			return (false);
		}
	}
	
	[HarmonyPatch(typeof(XRL.World.Capabilities.Cloning))]
	public class CloningPatch
	{
		[HarmonyPostfix]
        [HarmonyPatch("GenerateClone")]
		public static GameObject GenerateClone(
			GameObject Original,
			GameObject Actor,
			Cell Cell,
			bool DuplicateGear,
			bool BecomesCompanion,
			bool Budded,
			string Context,
			Func<GameObject, GameObject> MapInv,
			ref XRL.World.GameObject _go)
		{
			if (_go.HasPart("FearMyGlimmer"))
				_go.RemovePart("FearMyGlimmer");
			return _go;
		}
	}
}