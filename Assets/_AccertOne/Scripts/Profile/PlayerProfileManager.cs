using System;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.Profile
{
    public class PlayerProfileManager : MonoBehaviour
    {
        public static PlayerProfileManager Instance { get; private set; }

        public PlayerProfileData Profile { get; private set; }

        public event Action<PlayerProfileData> OnProfileChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Load();
        }

        public void Load()
        {
            Profile = SaveSystem.Load(GameConstants.SaveFileProfile, PlayerProfileData.CreateDefault);
            if (Profile.personalRecords == null || Profile.personalRecords.Count == 0)
            {
                Profile.personalRecords = PlayerProfileData.CreateDefault().personalRecords;
            }
            OnProfileChanged?.Invoke(Profile);
        }

        public void UpdateDriverIdentity(string driverName, int driverNumber, string nationality, int avatarIndex)
        {
            if (!string.IsNullOrWhiteSpace(driverName))
            {
                Profile.driverName = driverName.Trim().ToUpperInvariant();
                string prefix = Profile.driverName.Length >= 3 ? Profile.driverName.Substring(0, 3) : Profile.driverName;
                Profile.driverTag = $"{prefix}-{driverNumber:00}";
            }

            Profile.driverNumber = Mathf.Clamp(driverNumber, 1, 99);
            if (!string.IsNullOrWhiteSpace(nationality))
            {
                Profile.nationality = nationality.Trim().ToUpperInvariant();
            }
            Profile.avatarIndex = Mathf.Clamp(avatarIndex, 0, 5);
            Save();
        }

        public void Save()
        {
            SaveSystem.Save(GameConstants.SaveFileProfile, Profile);
            OnProfileChanged?.Invoke(Profile);
        }
    }
}
