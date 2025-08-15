using XRL.Messages;
using System;
using System.Linq;
using System.Collections.Generic;
using XRL.Language;
using XRL.World.Capabilities;
using XRL.UI;
using XRL.World.Parts;
using XRL.Rules;
using XRL.World;
using XRL;

namespace FearMyGlimmer.Parts
{
	[Serializable]
	public class FearMyGlimmerPart : XRL.World.IPart
	{
		public int	fear = 0;
		public long nextTurn = 0;
		public override bool WantTenTurnTick() => true;
		public override bool WantTurnTick() => true;
		public override bool WantHundredTurnTick() => true;
		
		public override void TurnTick(long turnnum)
		{
			if (nextTurn == 0)
				nextTurn = turnnum + 10000;
			if (this.fear > 0)
			{
				if (turnnum >= nextTurn)
				{
					this.fear--;
					XRL.Messages.MessageQueue.AddPlayerMessage("Time passes and your deeds are slowly forgotten. Your fear value decreased by 1 to: " + this.fear);
					nextTurn = turnnum + 5000;
				}
			}
			else 
			{nextTurn = turnnum + 10000;}
		}
		
		public override bool WantEvent(int ID, int cascade)
		{
			return base.WantEvent(ID, cascade) || ID == BeforeDeathRemovalEvent.ID;
		}
		
		public override bool HandleEvent(BeforeDeathRemovalEvent E)
		{
			GameObject killer = E.Killer;
			if (killer != null && killer.IsPlayer() && !this.ParentObject.HasStringProperty("FugueCopy"))
			{
				FearMyGlimmerPart playerFearMyGlimmer = (FearMyGlimmerPart)The.Player.GetPart("FearMyGlimmerPart");
				
				if (playerFearMyGlimmer != null)
				{					
					playerFearMyGlimmer.fear++;
					XRL.Messages.MessageQueue.AddPlayerMessage("They saw.\nYour fear value increased by 1 to: " + playerFearMyGlimmer.fear);
				}
			}
			return base.HandleEvent(E);
		}
	}
}