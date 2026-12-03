using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.Career
{
    [Serializable]
    public class CareerRoundEntry
    {
        public int roundNumber;
        public string grandPrixName;
        public string trackId;
        public string trackName;
        public int laps;
        public string status; // NEXT ROUND, UPCOMING, COMPLETED
        public string resultSummary;
    }

    [Serializable]
    public class CareerStandingEntry
    {
        public int position;
        public string driverName;
        public string teamName;
        public int points;
        public bool isPlayer;
    }

    [Serializable]
    public class CareerSaveData
    {
        public string seasonTitle = "2026 FORMULA WORKS CHAMPIONSHIP";
        public string teamName = "ACCERT MOTORSPORT";
        public string contractTier = "WORKS LEAD DRIVER";
        public int currentRound = 1;
        public int totalRounds = 5;
        public int championshipPoints = 0;
        public int seasonWins = 0;
        public int seasonPodiums = 0;
        public List<CareerRoundEntry> calendar = new List<CareerRoundEntry>();
        public List<CareerStandingEntry> standings = new List<CareerStandingEntry>();

        public static CareerSaveData CreateDefault()
        {
            return new CareerSaveData
            {
                calendar = new List<CareerRoundEntry>
                {
                    new CareerRoundEntry { roundNumber = 1, grandPrixName = "ITALIAN GRAND PRIX", trackId = "monza", trackName = "AUTODROMO NAZIONALE MONZA", laps = 15, status = "NEXT ROUND", resultSummary = "AWAITING GRID" },
                    new CareerRoundEntry { roundNumber = 2, grandPrixName = "BELGIAN GRAND PRIX", trackId = "spa", trackName = "CIRCUIT DE SPA-FRANCORCHAMPS", laps = 12, status = "UPCOMING", resultSummary = "--" },
                    new CareerRoundEntry { roundNumber = 3, grandPrixName = "AZERBAIJAN GRAND PRIX", trackId = "baku", trackName = "BAKU CITY CIRCUIT", laps = 14, status = "UPCOMING", resultSummary = "--" },
                    new CareerRoundEntry { roundNumber = 4, grandPrixName = "BRITISH GRAND PRIX", trackId = "silverstone", trackName = "SILVERSTONE GP CIRCUIT", laps = 15, status = "UPCOMING", resultSummary = "--" },
                    new CareerRoundEntry { roundNumber = 5, grandPrixName = "JAPANESE GRAND PRIX", trackId = "suzuka", trackName = "SUZUKA INTERNATIONAL", laps = 15, status = "UPCOMING", resultSummary = "--" },
                },
                standings = new List<CareerStandingEntry>
                {
                    new CareerStandingEntry { position = 1, driverName = "DRIVER 01", teamName = "ACCERT MOTORSPORT", points = 0, isPlayer = true },
                    new CareerStandingEntry { position = 2, driverName = "M. VERSTAP", teamName = "APEX BULL RACING", points = 0, isPlayer = false },
                    new CareerStandingEntry { position = 3, driverName = "C. LECLERC", teamName = "SCUDERIA ROSSO", points = 0, isPlayer = false },
                    new CareerStandingEntry { position = 4, driverName = "L. NORRIS", teamName = "PAPAYA WORKS", points = 0, isPlayer = false },
                    new CareerStandingEntry { position = 5, driverName = "G. RUSSELL", teamName = "SILVER STAR GP", points = 0, isPlayer = false },
                }
            };
        }
    }

    public class CareerManager : MonoBehaviour
    {
        public static CareerManager Instance { get; private set; }

        public CareerSaveData Data { get; private set; }
        public event Action OnCareerUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Data = SaveSystem.Load(GameConstants.SaveFileCareer, CareerSaveData.CreateDefault);
            if (Data.calendar == null || Data.calendar.Count == 0)
            {
                Data = CareerSaveData.CreateDefault();
            }
        }

        public CareerRoundEntry GetNextRound()
        {
            foreach (var r in Data.calendar)
            {
                if (r.status == "NEXT ROUND") return r;
            }
            return Data.calendar[0];
        }

        public void ResetLocalCareer()
        {
            Data = CareerSaveData.CreateDefault();
            SaveSystem.Save(GameConstants.SaveFileCareer, Data);
            OnCareerUpdated?.Invoke();
        }
    }
}
