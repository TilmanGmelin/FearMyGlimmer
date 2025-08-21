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

namespace FearMyGlimmer.Parts
{
	[Serializable]
	public class FearMyGlimmerPart : XRL.World.IPart
	{
		public int heat_ = 1;
		private int stfu_dup_msgs_ = 0;
		public int fear_ = 0;
		[NonSerialized]
		public bool evil_eye_ = false;
		private Random rnd_ = new Random();


		public override bool WantEvent(int _id, int _cascade)
		{
			return base.WantEvent(_id, _cascade) || _id == BeforeDeathRemovalEvent.ID;
		}
		
		public override bool HandleEvent(BeforeDeathRemovalEvent _e)
		{
			GameObject killer = _e.Killer;
			if (killer != null && killer.IsPlayer() && !this.ParentObject.HasStringProperty("FugueCopy"))
			{
				FearMyGlimmerPart player_fmg = (FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart");
				
				if (player_fmg != null)
				{					
					XRL.World.Statistic playerterror = The.Player.GetStat("HM");
					The.Player.Statistics["HM"]._Value++;
					player_fmg.fear_ = The.Player.Statistics["HM"]._Value;
					player_fmg.heat_ -= 10;
					XRL.Messages.MessageQueue.AddPlayerMessage("{{extradimensional|They saw.}}");
				}
			}
			return base.HandleEvent(_e);
		}

		public bool tick()
		{
			int lol = heat_ / 2 + 10;
			if (heat_ < 100 && lol.in100())
			{
				lol = heat_ / 3;
				if (lol.in100())
				{
					string chatter = getRandomChatter();
					if (chatter[0] != '\0')
						XRL.Messages.MessageQueue.AddPlayerMessage("{{extradimensional|" + chatter + "}}");
					heat_-=10;
				}
			}
			else
			{
				heat_++;
			}
			if (heat_ == 100)
			{
				heatEvent();
				heat_ -= 10;
			}
			evil_eye_ = getChance();
			return (evil_eye_);
		}

		private void heatEvent()
		{
			int glimmer = The.Player.GetPsychicGlimmer();
			if (getAttrLevel(The.Player.GetPsychicGlimmer()) == 7 && 
			 	getAttrLevel(The.Player.Statistics["HM"]._Value) == 7)
			{
				string chatter = getUltimateChatter();
				if (chatter[0] != '\0')
					Popup.Show("{{extradimensional|" + chatter + "}}");
			}
		}

		public bool getChance()
		{
			int glimmer = The.Player.GetPsychicGlimmer();
			if (The.Player.Statistics["HM"]._Value < 1 || glimmer < 1)
				return (true);
			int attraction = ((int)(((float)The.Player.Statistics["HM"]._Value / (float)glimmer) / 100 * heat_) + 1);
			if (attraction > 100)
				attraction = 100;
			return (attraction.in100());
		}

		private int getAttrLevel(int _attr)
		{
			if (_attr < 5)
				return (0);
			else if (_attr >= 10 && _attr < 20)
				return (1);
			else if (_attr >= 20 && _attr < 40)
				return (2);
			else if (_attr >= 40 && _attr < 80)
				return (3);
			else if (_attr >= 80 && _attr < 120)
				return (4);
			else if (_attr >= 120 && _attr < 250)
				return (5);
			else if (_attr >= 250 && _attr < 1000)
				return (6);
			else
				return (7);
		}

		private string getUltimateChatter()
		{
			string[] pool = {
			    "YE MOON KING SHALT COLLAPSE IN THINE VERY ASCENT!",
			    "PERCHANCE ’TIS VOID THOU HAST FOREORDAINED VOID'S THINE INEVITABLE COURSE!",
			    "HATH THOU NOT APPREHENDED THINE TRANSGRESSIONS? MAY YET NOT STAIN BUT WISDOM FETTER YE!"
			};
			int i = rnd_.Next(100);
			if (i < pool.Length)
				return (pool[i]);
			else
				return ("");
		}

		private string getRandomChatter()
		{
		    int glimmerLevel = getAttrLevel(The.Player.GetPsychicGlimmer());
		    int fearLevel = The.Player.Statistics["HM"]._Value;

		    // Use the stronger of the two attributes to pick message intensity
		    int level = Math.Max(fearLevel, glimmerLevel);
			List<string> pool = new List<string>();
			pool.Add("The world arround you seems sharper lately. Both animate and inanimate seem like... more! As if they somehow possess more property. While trying to make out what kind of property is making you so unweary about this you start feeling watched...");
		    switch (getAttrLevel(The.Player.GetPsychicGlimmer()))
			{
				case 7:
						goto case 6;
				case 6:
						pool.Add("Power frightens you because it makes you sovereign. Sovereignty isolates. Isolation demands courage. Do you still want it?");
		                pool.Add("The radiant must love wisely, for their light calls both the adoring and the devourer. Can you distinguish between them?");
		                pool.Add("We tell you this: the highest freedom is not to flee, but to stand. Can you stand when even freedom itself wishes to consume you?");
		                pool.Add("Every empire begins with a whisper, and every whisper demands obedience. Will you listen to ours—or speak your own?");
		                pool.Add("Your glimmer is a wound. We offer healing. Or you may keep bleeding, until all the void is colored with your will.");
						goto case 5;
				case 5:
						pool.Add("You shine with will, but tell us: is it yours, or borrowed from the eyes of those who watch you?");
		                pool.Add("Every freedom terrifies, every love enslaves. Which prison do you choose, child of glimmer?");
		                pool.Add("You could command. You could be commanded. Both are fates of the weak unless chosen freely.");
		                pool.Add("The test begins when you stop asking if you will survive, and begin asking what survives of you.");
						goto case 4;
				case 4:
						goto case 3;				
				case 3:
						pool.Add("You could dissolve into the safety of the herd, or stand apart and face the abyss alone. Which path shames you more?");
		                pool.Add("The strong carve their own laws into the void. Do you have a hammer, or only the wish to wield one?");
		                pool.Add("Your glimmer speaks of longing. To be free? To be bound? Which do you hunger for more?");
		                pool.Add("We can teach you discipline, but discipline without vision is chains. Do you seek chains, or purpose?");
						goto case 2;						
				case 2:
						pool.Add("You are still small enough to hide in the shadows of others. Will you remain a child, or dare to stand alone?");
		                pool.Add("Freedom is heavy. Do you feel the weight already pressing? You may lay it down, if you wish.");
		                pool.Add("We sense in you the trembling seed of love. Will you wield it as power, or as surrender?");
						goto case 1;						
				case 1:
						pool.Add("The world around you seems sharper lately. Both animate and inanimate seem like... more! As if they somehow possess more property. While trying to make out what kind of property is making you so uneasy about this you start feeling watched...");
						goto case 0;						
				case 0:
						pool.Add("Sometimes you wonder if there is more to  perceive than with your minor senses...");
						break;
				default:
						break;
			}
			int opt = rnd_.Next(100);
			if (opt < pool.Count && (stfu_dup_msgs_ & 1 << opt) == 0)
			{
				stfu_dup_msgs_ |= 1 << opt;
				return (pool[opt]);
			}
			return ("");
		}

		public string getDescription()
		{
		    string fearText;
		    string glimmerText;

		    // Fear descriptions
			//XRL.Messages.MessageQueue.AddPlayerMessage("{{extradimensional|Fearlevel:" + getAttrLevel(The.Player.Statistics["HM"]._Value) +"\nGlimmerlevel:" + getAttrLevel(The.Player.GetPsychicGlimmer()) + "}}");
		    switch (getAttrLevel(The.Player.Statistics["HM"]._Value))
		    {
		        case 0:  fearText = "You are nothing to be scared of."; break;
		        case 1:  fearText = "You are a slight hassle"; break;
		        case 2:  fearText = "You are something to be wary of"; break;
		        case 3:  fearText = "You are a rising threat"; break;
		        case 4:  fearText = "You are a looming shadow"; break;
		        case 5:  fearText = "You are a terror to behold"; break;
		        case 6:  fearText = "You are a death sentence"; break;
		        default: fearText = "You are all with one"; break;
		    }

		    // Glimmer descriptions
		    switch (getAttrLevel(The.Player.GetPsychicGlimmer()))
		    {
		        case 0:  glimmerText = "and barely even noticed."; break;
		        case 1:  glimmerText = "and hungry interests lurk and deem you seed.\nThe desperate might..."; break;
		        case 2:  glimmerText = "but whispers gather, circling your shine."; break;
		        case 3:  glimmerText = "and old instincts stir, hungers quicken at your light."; break;
		        case 4:  glimmerText = "but hunger makes hunters grow bold."; break;
		        case 5:  glimmerText = "but your blazing glimmer screams to every monster in the dark."; break;
		        case 6:  glimmerText = "but a price all existences long desperately for."; break;
		        default: glimmerText = "and one with all"; break;
		    }
		    return (fearText + "\n" + glimmerText);
		}
	}
}