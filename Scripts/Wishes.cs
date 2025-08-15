using XRL.Wish;
using XRL;
using XRL.UI;
using FearMyGlimmer.Parts;
using XRL.World.Parts;

[HasWishCommand]
public class FearMyGlimmerWishHandler
{
  // Handles "testwish" with nothing else! (no string param)
  [WishCommand(Command = "FearMyGlimmer")]
  public static void TestWishHandler()
  {
	int glimmer = ((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).fear;
	if (glimmer == null)
		Popup.Show("ops");
		
    Popup.Show(glimmer + " fear");
     // if we return void, it assumes we handled it
  }
  
  [WishCommand(Command = "mutateMe")]
  public static void TestWishHandler2()
  {
	Leveler.RapidAdvancement(3, The.Player);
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