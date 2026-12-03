using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.SpecialDeals
{
    [Serializable]
    public class SpecialDealItem
    {
        public string id;
        public string title;
        public string categoryTag; // LIVERY COLLECTION, VEHICLE OFFER, COSMETIC, REWARD
        public string subtitle;
        public string description;
        public string availabilityLabel;
        public string previewArtworkKey;
        public bool isBookmarked;
    }

    [Serializable]
    public class DealsSaveData
    {
        public List<string> bookmarkedIds = new List<string>();
    }

    public class SpecialDealsManager : MonoBehaviour
    {
        public static SpecialDealsManager Instance { get; private set; }

        public IReadOnlyList<SpecialDealItem> Items => _items;
        private readonly List<SpecialDealItem> _items = new List<SpecialDealItem>();
        private DealsSaveData _save;

        public event Action OnDealsUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _save = SaveSystem.Load(GameConstants.SaveFileDeals, () => new DealsSaveData());
            BuildCatalog();
        }

        private void BuildCatalog()
        {
            _items.Clear();
            _items.Add(new SpecialDealItem
            {
                id = "deal_works_crimson",
                title = "ACCERT WORKS CRIMSON EDITION",
                categoryTag = "LIVERY COLLECTION",
                subtitle = "SEASON LAUNCH SHOWCASE",
                description = "Signature deep racing-red and exposed matte carbon weave livery package ready to apply when chassis arrives in Bay 01.",
                availabilityLabel = "STORE INTEGRATION PENDING",
                previewArtworkKey = "Mode_Career"
            });
            _items.Add(new SpecialDealItem
            {
                id = "deal_night_pack",
                title = "FLOODLIGHT CARBON SPEC",
                categoryTag = "COSMETIC PACK",
                subtitle = "AERO & WHEEL TRIM",
                description = "Satin obsidian bodywork with anodized crimson wheel-nut detailing and pit-crew garage emblem.",
                availabilityLabel = "STORE INTEGRATION PENDING",
                previewArtworkKey = "Mode_OnlineMultiplayer"
            });
            _items.Add(new SpecialDealItem
            {
                id = "deal_founder_chassis",
                title = "AC-26 WORKS CHASSIS SLOT",
                categoryTag = "VEHICLE OFFER",
                subtitle = "PRIMARY GARAGE BAY",
                description = "Reserved works Formula chassis showcase slot. Drop in vehicle prefab via CarPresentationController when ready.",
                availabilityLabel = "LOCAL SHOWCASE PREVIEW",
                previewArtworkKey = "Mode_HotLap"
            });
            _items.Add(new SpecialDealItem
            {
                id = "deal_academy_reward",
                title = "ACADEMY MILESTONE EMBLEMS",
                categoryTag = "REWARD TIER",
                subtitle = "CAREER PROGRESSION",
                description = "Unlockable helmet visor trims and driver card insignia tied to clean-lap career milestones.",
                availabilityLabel = "LOCAL REWARD TRACK",
                previewArtworkKey = "Mode_FreePractice"
            });

            foreach (var item in _items)
            {
                item.isBookmarked = _save.bookmarkedIds.Contains(item.id);
            }
        }

        public void ToggleBookmark(string itemId)
        {
            var item = _items.Find(x => x.id == itemId);
            if (item == null) return;

            item.isBookmarked = !item.isBookmarked;
            if (item.isBookmarked && !_save.bookmarkedIds.Contains(itemId))
            {
                _save.bookmarkedIds.Add(itemId);
            }
            else if (!item.isBookmarked)
            {
                _save.bookmarkedIds.Remove(itemId);
            }

            SaveSystem.Save(GameConstants.SaveFileDeals, _save);
            OnDealsUpdated?.Invoke();
        }
    }
}
