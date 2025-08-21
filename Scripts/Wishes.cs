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

[HasWishCommand]
public class FearMyGlimmerWishHandler
{
  
  [WishCommand(Command = "mutateMe")]
  public static void TestWishHandler2()
  {
	Leveler.RapidAdvancement(3, The.Player);
  }

  [WishCommand(Command = "fearMe")]
  public static void TestWishHandler122()
  {
	The.Player.Statistics["HM"]._Value += 50;
  }
  
  [WishCommand(Command = "tilmutant")]
  public static void T1estWishHandler23()
	{
		Mutations m = The.Player.GetPart("Mutations") as Mutations;
		
		m.AddMutation("HeightenedStrength");
		m.AddMutation("ElectricalGeneration");
		m.AddMutation("ElectromagneticPulse");
		m.AddMutation("FreezingRay");
		m.AddMutation("HeightenedSpeed");
		m.AddMutation("MultipleArms");
		m.AddMutation("MultipleLegs");
		m.AddMutation("Phasing");
		m.AddMutation("PhotosyntheticSkin");
		m.AddMutation("Regeneration");
		m.AddMutation("HeightenedAgility");
		m.AddMutation("TwoHeaded");
		m.AddMutation("TwoHearted");
		m.AddMutation("Beguiling");
		m.AddMutation("Burgeoning");
		m.AddMutation("Clairvoyance");
		m.AddMutation("Confusion");
		m.AddMutation("Cryokinesis");
		m.AddMutation("Disintegration");
		m.AddMutation("Domination");
		m.AddMutation("WillForce");
		m.AddMutation("ForceBubble");
		m.AddMutation("ForceWall");
		m.AddMutation("LightManipulation");
		m.AddMutation("MentalMirror");
		m.AddMutation("Precognition");
		m.AddMutation("Psychometry");
		m.AddMutation("Pyrokinesis");
		m.AddMutation("SensePsychic");
		m.AddMutation("StunningForce");
		m.AddMutation("SunderMind");
	
		m.AddMutation("LifeDrain");
		m.AddMutation("Telepathy");
		m.AddMutation("Teleportation");
		m.AddMutation("TimeDilation");
		m.AddMutation("StunningForce");
		m.AddMutation("TeleportOther");
	}
	
	[WishCommand(Command = "tilgigantic")]
	public static void T1estWishHandler23123()
	{
		XRL.World.GameObject wpn = The.Player.Body.GetMainWeapon();
		if (wpn == null)
			return;
		if (!wpn.HasPart("ModGigantic"))
			wpn.AddPart<XRL.World.Parts.ModGigantic>(new XRL.World.Parts.ModGigantic());
	}
}