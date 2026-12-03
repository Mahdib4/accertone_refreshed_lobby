using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.Events
{
    [Serializable]
    public class MotorsportEventEntry
    {
        public string id;
        public string title;
        public string category; // FEATURED, UPCOMING
        public string trackId;
        public string trackName;
        public string scheduleLabel;
        public string formatSummary;
        public string rulesSummary;
        public bool isRegistered;
    }

    [Serializable]
    public class EventsSaveData
    {
        public List<string> registeredEventIds = new List<string>();
    }

    public class EventsManager : MonoBehaviour
    {
        public static EventsManager Instance { get; private set; }

        public IReadOnlyList<MotorsportEventEntry> Events => _events;
        private readonly List<MotorsportEventEntry> _events = new List<MotorsportEventEntry>();
        private EventsSaveData _save;

        public event Action OnEventsUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _save = SaveSystem.Load(GameConstants.SaveFileEvents, () => new EventsSaveData());
            BuildCatalog();
        }

        private void BuildCatalog()
        {
            _events.Clear();
            _events.Add(new MotorsportEventEntry
            {
                id = "evt_monza_shakedown",
                title = "WORKS SHAKEDOWN: MONZA",
                category = "FEATURED",
                trackId = "monza",
                trackName = "AUTODROMO NAZIONALE MONZA",
                scheduleLabel = "LOCAL EVENT // OFFLINE CATALOG",
                formatSummary = "10-Lap Low-Drag Validation Run | Dry Conditions",
                rulesSummary = "Single-chassis shakedown session. Local entry state saved; online leaderboards await backend connection."
            });
            _events.Add(new MotorsportEventEntry
            {
                id = "evt_spa_endurance",
                title = "ARDENNES CHALLENGE",
                category = "FEATURED",
                trackId = "spa",
                trackName = "CIRCUIT DE SPA-FRANCORCHAMPS",
                scheduleLabel = "LOCAL EVENT // OFFLINE CATALOG",
                formatSummary = "12-Lap Sprint | Variable Cloud Cover",
                rulesSummary = "Mandatory pit stop window on Lap 5-8. Offline preview entry until live events service is linked."
            });
            _events.Add(new MotorsportEventEntry
            {
                id = "evt_baku_night",
                title = "CASPIAN STREET TRIAL",
                category = "UPCOMING",
                trackId = "baku",
                trackName = "BAKU CITY CIRCUIT",
                scheduleLabel = "UPCOMING // LOCAL SCHEDULE",
                formatSummary = "Time Attack Format | Fresh Soft Compound",
                rulesSummary = "Clean lap sectors required; wall contact invalidates attempt."
            });
            _events.Add(new MotorsportEventEntry
            {
                id = "evt_suzuka_apex",
                title = "SUZUKA TECHNICAL CUP",
                category = "UPCOMING",
                trackId = "suzuka",
                trackName = "SUZUKA INTERNATIONAL",
                scheduleLabel = "UPCOMING // LOCAL SCHEDULE",
                formatSummary = "15-Lap High-Downforce Setup Event",
                rulesSummary = "Full damage & tyre wear ruleset configured for future race server deployment."
            });

            foreach (var e in _events)
            {
                e.isRegistered = _save.registeredEventIds.Contains(e.id);
            }
        }

        public void ToggleRegistration(string eventId)
        {
            var evt = _events.Find(x => x.id == eventId);
            if (evt == null) return;

            evt.isRegistered = !evt.isRegistered;
            if (evt.isRegistered && !_save.registeredEventIds.Contains(eventId))
            {
                _save.registeredEventIds.Add(eventId);
            }
            else if (!evt.isRegistered)
            {
                _save.registeredEventIds.Remove(eventId);
            }

            SaveSystem.Save(GameConstants.SaveFileEvents, _save);
            OnEventsUpdated?.Invoke();
        }
    }
}
