using System;
using System.Collections.Generic;

namespace AccertOne.Profile
{
    [Serializable]
    public class PersonalLapRecord
    {
        public string trackName;
        public string bestLapFormatted;
        public string tyreCompound;
        public string sourceLabel;
    }

    [Serializable]
    public class PlayerProfileData
    {
        public string driverName = "DRIVER 01";
        public string driverTag = "ACC-01";
        public int driverNumber = 14;
        public string nationality = "WORKS ACADEMY";
        public int avatarIndex = 0;
        public int level = 1;
        public int currentXp = 320;
        public int xpToNextLevel = 1000;
        public string licenseClass = "LOCAL PROVISIONAL";
        public long teamCredits = 0;

        public int racesCompleted = 0;
        public int podiums = 0;
        public int polePositions = 0;
        public int totalLapsDriven = 0;
        public float cleanDrivingRating = 98.4f;
        public List<PersonalLapRecord> personalRecords = new List<PersonalLapRecord>();

        public static PlayerProfileData CreateDefault()
        {
            return new PlayerProfileData
            {
                driverName = "DRIVER 01",
                driverTag = "ACC-01",
                driverNumber = 14,
                nationality = "WORKS ACADEMY",
                avatarIndex = 0,
                level = 1,
                currentXp = 320,
                xpToNextLevel = 1000,
                licenseClass = "LOCAL PROVISIONAL",
                teamCredits = 0,
                racesCompleted = 0,
                podiums = 0,
                polePositions = 0,
                totalLapsDriven = 0,
                cleanDrivingRating = 98.4f,
                personalRecords = new List<PersonalLapRecord>
                {
                    new PersonalLapRecord { trackName = "Autodromo Nazionale Monza", bestLapFormatted = "--:--.---", tyreCompound = "SOFT", sourceLabel = "NO LOCAL TIME SET" },
                    new PersonalLapRecord { trackName = "Circuit de Spa-Francorchamps", bestLapFormatted = "--:--.---", tyreCompound = "MEDIUM", sourceLabel = "NO LOCAL TIME SET" },
                    new PersonalLapRecord { trackName = "Baku City Circuit", bestLapFormatted = "--:--.---", tyreCompound = "SOFT", sourceLabel = "NO LOCAL TIME SET" },
                    new PersonalLapRecord { trackName = "Silverstone GP Circuit", bestLapFormatted = "--:--.---", tyreCompound = "MEDIUM", sourceLabel = "NO LOCAL TIME SET" },
                    new PersonalLapRecord { trackName = "Suzuka International", bestLapFormatted = "--:--.---", tyreCompound = "SOFT", sourceLabel = "NO LOCAL TIME SET" },
                }
            };
        }
    }
}
