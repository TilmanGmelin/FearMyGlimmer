using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XRL.Language;
using XRL.UI;
using XRL.Wish;
using XRL.World.Parts;
using XRL;
using XRL.Core;
using XRL.World;

//holds a global list of forgable items filled in at game start/load
//i stay more compatible with item expansions this way, but some might break though the sorting algo and have unwanted items listed. 
//just ping me about it in discord and ill update the sorting algo accordingly
#nullable disable

[HasCallAfterGameLoadedAttribute]
[PlayerMutator]
public class FearMyGlimmerPlayerMutator : IPlayerMutator
{
	public void mutate(GameObject player)
	{
		player.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
	}
	
	[CallAfterGameLoadedAttribute]
	public static void MyLoadGameCallback()
	{
		if (!The.Player.HasPart("FearMyGlimmer"))
			The.Player.AddPart<FearMyGlimmer.Parts.FearMyGlimmerPart>(new FearMyGlimmer.Parts.FearMyGlimmerPart());
	}
}