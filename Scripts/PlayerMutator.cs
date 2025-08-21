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


//holds a global list of forgable items filled in at game start/load
//i stay more compatible with item expansions this way, but some might break though the sorting algo and have unwanted items listed. 
//just ping me about it in discord and ill update the sorting algo accordingly
#nullable disable

[HasCallAfterGameLoadedAttribute]
[PlayerMutator]
public class FearMyGlimmerPlayerMutator : IPlayerMutator
{
	public static bool init = false;
	public void mutate(GameObject _player)
	{
		if (!init)
		{
			//Where there is light there is dark. and from the dark they came
			if (!XRL.World.Statistic.StatDisplayNames.ContainsKey("HM"))
				XRL.World.Statistic.StatDisplayNames["HM"] = "abyss resistance";
			if (!XRL.World.Statistic.StatCapitalizedDisplayNames.ContainsKey("HM"))
				XRL.World.Statistic.StatCapitalizedDisplayNames["HM"] = "Abyss Resistance";
			if (!XRL.World.Statistic.StatShortNames.ContainsKey("HM"))
				XRL.World.Statistic.StatShortNames["HM"] = "HM";
			if (!XRL.World.Statistic.StatTitleCaseShortNames.ContainsKey("HM"))
				XRL.World.Statistic.StatTitleCaseShortNames["HM"] = "Hm";
			
			//adds soul to the player
			if (!_player.HasPart("FearMyGlimmer"))
				_player.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
			//add HM to player

			if (!_player.HasStat("HM"))
				_player.Statistics["HM"] =  new Statistic("HM", -2147483647, 2147483646, ((FearMyGlimmer.Parts.FearMyGlimmerPart)_player.GetPart("FearMyGlimmerPart")).fear_, _player);
			
			//add HM to CharacterStatusScreen
			var resistanceAttributeField = typeof(Qud.UI.CharacterStatusScreen).GetField("ResistanceAttributes", BindingFlags.NonPublic | BindingFlags.Static);
			var oldResistanceAttributes = (string[])resistanceAttributeField.GetValue(null);
			if (oldResistanceAttributes.Contains("HM"))
				return;
			var newResistanceAttributes = oldResistanceAttributes
			    .Concat(new[] { "HM" })
			    .ToArray();
			resistanceAttributeField.SetValue(null, newResistanceAttributes);
		}
	}
	
	[CallAfterGameLoadedAttribute]
	public static void MyLoadGameCallback()
	{
		if (!init)
		{
			if (!XRL.World.Statistic.StatDisplayNames.ContainsKey("HM"))
				XRL.World.Statistic.StatDisplayNames["HM"] = "abyss resistance";
			if (!XRL.World.Statistic.StatCapitalizedDisplayNames.ContainsKey("HM"))
				XRL.World.Statistic.StatCapitalizedDisplayNames["HM"] = "Abyss Resistance";
			if (!XRL.World.Statistic.StatShortNames.ContainsKey("HM"))
				XRL.World.Statistic.StatShortNames["HM"] = "HM";
			if (!XRL.World.Statistic.StatTitleCaseShortNames.ContainsKey("HM"))
				XRL.World.Statistic.StatTitleCaseShortNames["HM"] = "Hm";
			//Where there is light there is dark. and from the dark they came
			
			//adds soul to the player
			if (!The.Player.HasPart("FearMyGlimmer"))
				The.Player.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
			//add HM to player

			if (!The.Player.HasStat("HM"))
				The.Player.Statistics["HM"] =  new Statistic("HM", -2147483647, 2147483646, ((FearMyGlimmer.Parts.FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart")).fear_, The.Player);
			
			//add HM to CharacterStatusScreen
			var resistanceAttributeField = typeof(Qud.UI.CharacterStatusScreen).GetField("ResistanceAttributes", BindingFlags.NonPublic | BindingFlags.Static);
			var oldResistanceAttributes = (string[])resistanceAttributeField.GetValue(null);
			if (oldResistanceAttributes.Contains("HM"))
				return;
			var newResistanceAttributes = oldResistanceAttributes.Concat(new[] { "HM" }).ToArray();
			resistanceAttributeField.SetValue(null, newResistanceAttributes);
		}
	}
}

