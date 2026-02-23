using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.src.dustin.Classes
{
    class GameManager
    {
        bool gameRunning = false;

        GameSession pausedGame;
        GameSession AIDemoSession;
        GameSession currSession;
        DateTime currentTime = new DateTime();
        DateTime lastEventTime = new DateTime();
        float timeSinceLastEvent = 0.0f;
        float AIDemoStartTime = 300.0f; //time in seconds until AI demo starts after last event
        bool AIDemoStarted = false;

        public GameManager()
        {
            currSession = null;
            currentTime = DateTime.Now;
            lastEventTime = DateTime.Now;
            timeSinceLastEvent = currentTime.Subtract(lastEventTime).Seconds; //just testing this out this is how we know when to start AI Demo
        }









        //redirect start game function to game session so UI/HUD system can just deal with this class only.
        public void StartGame(string[] args)
        {
            currSession = new GameSession();
            this.gameRunning = true;
            currSession.startGame(args);

        }

        //gane loop extension
        public void Update()
        {
            //update game session
            if (timeSinceLastEvent > AIDemoStartTime)
            { 
                
            }





        }

        // some event has happened
        public void Update(string eventType, string[] args) 
        {
        
        }

        private void startAIDemo()
        {
            gameRunning = false;
            AbstractPlayer currAIPlayer = new AI_Player();
            GameData AIGameData = new GameData();
            AIDemoStarted = true;
            //start AI demo game session
            AIDemoSession = new GameSession();
            AIDemoSession.setPlayer(currAIPlayer);
            AIDemoSession.setGameData(AIGameData);
            string[] args = new string[1];
            args[0] = "AIDemo";
            pausedGame = currSession;
            currSession = AIDemoSession;
            //Old game session is paused and stored in case we want to return to it after the AI demo is done.
            //Now we can run the current Session as if it's a normal session but the AI will find a way to run the controls later.


            currSession.startGame(args);
            //This should work as a way to wire in the AI demo later.
            //now we can focus on the rest of the game logic and figure out a brain for the AI demo after.

        }

        private void stopAIDemo()
        {
            AIDemoStarted = false;
            AIDemoSession = null;
            gameRunning = true;
            currSession = pausedGame;

        }

    }
}
