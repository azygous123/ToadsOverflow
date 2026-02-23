using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.src.dustin.Classes
{
    class GameRules
    {
        int MaxRounds;
        float hitPointScalar;
        float moneyDroppedScalar;
        float roundMoney;
        float enemySpeedScalar;
        int initialLives;
        int selectedDifficulty;
        int selectedMap;
        struct selectedMode
        {
            int ID;
            string name;
            float difficultyScalar;

        };


        struct AudioSettings
        {             
            float musicVolume;
            float sfxVolume;
        }

        


        public GameRules() 
        {
            selectedMode currMode = new selectedMode();
            MaxRounds = 10;
            hitPointScalar = 1.0f;
            moneyDroppedScalar = 1.0f;
            roundMoney = 100.0f;
            enemySpeedScalar = 1.0f;
            initialLives = 20;
            selectedDifficulty = 0;
            selectedMap = 0;
        }

        public void SetDifficulty(int diff)
        {
            selectedDifficulty = diff;
        }


    }
}
