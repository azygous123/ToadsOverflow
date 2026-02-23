using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.src.dustin.Classes
{
    class AbstractPlayer
    {
        int UserID; // If we want save states or just something to identify the player can use this constructor to do that later.
        string Name;

        int CurrentRound;




        public AbstractPlayer()
        { 
        
        
        
        }

        public AbstractPlayer(int UserID, string Name)
        {
            this.UserID = UserID;
            this.Name = Name;
        }



    }


}
