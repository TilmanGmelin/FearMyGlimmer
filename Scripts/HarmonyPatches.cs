using ConsoleLib.Console;
using Qud.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using XRL;
using XRL.Core;
using XRL.Language;
using XRL.Messages;
using XRL.Rules;
using XRL.UI;
using XRL.UI.Framework;
using XRL.Wish;
using XRL.World;
using XRL.World.Capabilities;
using XRL.World.Parts;
using XRL.World.Parts.Mutation;
using FearMyGlimmer;
using HarmonyLib;

namespace FearMyGlimmer.HarmonyPatches
{
	[HarmonyPatch(typeof(XRL.PsychicHunterSystem))]
	public class PsychicHunterSystemPatch
	{
		[HarmonyPrefix]
        [HarmonyPatch(typeof(XRL.PsychicHunterSystem), "HandleEvent")]
		public static bool HandleEvent(ZoneActivatedEvent E)
		{
			return (((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).tick());
		}

		[HarmonyPrefix]
        [HarmonyPatch(typeof(XRL.PsychicHunterSystem), "PlaceHunter")]
		public static bool PlaceHunter(
			Zone Zone,
		    XRL.World.GameObject Hunter,
		    Cell Cell,
		    bool TeleportSwirl,
		    string TeleportColor)
		{
			Hunter.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
			return  (((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).evil_eye_);
		}
	}
	
	[HarmonyPatch(typeof(XRL.World.Capabilities.Cloning))]
	public class CloningPatch
	{
	    [HarmonyPostfix]
	    [HarmonyPatch("GenerateClone", new Type[] { 
	        typeof(GameObject), 
	        typeof(GameObject), 
	        typeof(Cell), 
	        typeof(bool), 
	        typeof(bool), 
	        typeof(bool), 
	        typeof(string), 
	        typeof(Func<GameObject, GameObject>) 
	    })]
	    public static void GenerateClone(
	        GameObject Original,
	        GameObject Actor,
	        Cell Cell,
	        bool DuplicateGear,
	        bool BecomesCompanion,
	        bool Budded,
	        string Context,
	        Func<GameObject, GameObject> MapInv,
	        ref GameObject __result)
	    {
	        if (__result?.HasPart("FearMyGlimmer") == true)
	            __result.RemovePart("FearMyGlimmer");
	    }
	}

	[HarmonyPatch(typeof(XRL.World.Statistic))]
	public class StatisticPatch
	{
		[HarmonyPostfix]
		[HarmonyPatch(typeof(XRL.World.Statistic), "GetHelpText")]
	    public static void HandleHighlightAttribute(ref string __result, XRL.World.Statistic __instance)
	    {
			if (__instance.Name == "HM")
				__result = "The {{entropic|Darkness}} contradicts and reflects virtues. For {{extradimensional|Light}} came from and disperses in {{entropic|Dark}} and from the {{entropic|Dark}} they came.\n"
					+ "Lowers esper hunter invasion chance.\n\n"
					+ ((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).getDescription()
					+ (The.Player.Statistics["HM"]._Value < 0 ? "\nYou are hated!" : "");			
	    }
	}

	[HarmonyPatch(typeof(XRL.World.Conversations.Parts.WaterRitual))]
	public class WaterRitualPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch(typeof(XRL.World.Conversations.Parts.WaterRitual), "PerformRitual")]
	    public static void PerformRitual()
	    {
			The.Player.Statistics["HM"]._Value += 5;
			((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).fear_ = The.Player.Statistics["HM"]._Value;
	    }
	}

	[HarmonyPatch(typeof(XRL.World.AfterDieEvent))]
	public class AfterDieEventPatch
	{
		[HarmonyPrefix]
		[HarmonyPatch(typeof(XRL.World.AfterDieEvent), "Send")]
	    public static void Send(
			GameObject Dying,
    		GameObject Killer,
    		GameObject Weapon,
    		GameObject Projectile,
    		bool Accidental,
    		bool AlwaysUsePopups,
    		string KillerText,
    		string Reason,
    		string ThirdPersonReason)
	    {
			if (!Accidental && Killer == The.Player && Dying.HasIntProperty("WaterRitualed"))
			{
				The.Player.Statistics["HM"]._Value -= 100;
				((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).fear_ = The.Player.Statistics["HM"]._Value;
			}
	    }
	}
}
