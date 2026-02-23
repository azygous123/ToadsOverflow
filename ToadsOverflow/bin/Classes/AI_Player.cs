using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Assets.src.dustin.Classes
{
    class AI_Player : AbstractPlayer
    {
        public AI_Player()
        {


        }
        public AI_Player(int UserID, string Name) : base(UserID, Name)
        {
            UserID = -1; // AI players will have a UserID of -1 to differentiate them from human players.
            Name = "@@ai_player"; // AI players will have a default name of "@@ai_player" to differentiate them from human players.

        }



    }
}
