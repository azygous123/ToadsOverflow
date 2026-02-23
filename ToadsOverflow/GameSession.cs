using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.src.dustin.Classes
{
    class GameSession
    {
        GameRules currGameRules;
        AbstractPlayer currPlayer;
        GameData currGameData;
        MapData currMapData;

        public GameSession() 
        {
            // initialize game data, rules, map, and player
            // Null until game starts so we don't waste resources on initializing them until we need to
            currGameData = null;
            currPlayer = null;
            currGameRules = null;
            currMapData = null;

            // a game session manager will keep an instance of the currGameSession
            // this is one instance of a game session. Basically the essence of the game itself. 
            // we can have another gamesession like AI. So swaping between the two will be straight forward.

        }

        public void startGame(string[] args)
        { 
            
        }

        public void setPlayer(AbstractPlayer p)
        {
            currPlayer = p;
        }
        public void setMapData(string [] md)
        {
            currMapData = md;
        }

        public void setGameData(GameData gameData)
        {
            currGameData = gameData;
        }

    }
}
