using System;
using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Persistence;
using UnityEngine;

namespace AccertOne.Garage
{
    public class GarageManager : MonoBehaviour
    {
        public static GarageManager Instance { get; private set; }

        [SerializeField] private CarPresentationController presentationController;

        public GarageCategory ActiveCategory { get; private set; } = GarageCategory.PaintLivery;
        public GarageSaveData SaveData { get; private set; }
        public IReadOnlyList<PaintSwatchDefinition> Swatches => _swatches;
        public IReadOnlyList<SetupPresetDefinition> Presets => _presets;

        public bool HasMountedVehicle => presentationController != null && presentationController.HasMountedVehicle;
        public string MountedVehicleName => presentationController != null ? presentationController.MountedVehicleName : "NONE (EMPTY BAY)";

        public event Action OnGarageStateChanged;

        private readonly List<PaintSwatchDefinition> _swatches = new List<PaintSwatchDefinition>
        {
            new PaintSwatchDefinition
            {
                id = "accert_works_red",
                displayName = "ACCERT WORKS CRIMSON",
                primaryColor = new Color(0.776f, 0.157f, 0.196f, 1f),
                accentColor = new Color(0.949f, 0.949f, 0.941f, 1f),
                metallic = 0.35f,
                smoothness = 0.84f
            },
            new PaintSwatchDefinition
            {
                id = "obsidian_carbon",
                displayName = "OBSIDIAN CARBON",
                primaryColor = new Color(0.08f, 0.09f, 0.10f, 1f),
                accentColor = new Color(0.776f, 0.157f, 0.196f, 1f),
                metallic = 0.25f,
                smoothness = 0.58f
            },
            new PaintSwatchDefinition
            {
                id = "gunmetal_titanium",
                displayName = "GUNMETAL TITANIUM",
                primaryColor = new Color(0.22f, 0.24f, 0.27f, 1f),
                accentColor = new Color(0.776f, 0.157f, 0.196f, 1f),
                metallic = 0.85f,
                smoothness = 0.78f
            },
            new PaintSwatchDefinition
            {
                id = "burgundy_heritage",
                displayName = "SCUDERIA BURGUNDY",
                primaryColor = new Color(0.45f, 0.08f, 0.12f, 1f),
                accentColor = new Color(0.88f, 0.88f, 0.86f, 1f),
                metallic = 0.62f,
                smoothness = 0.86f
            },
            new PaintSwatchDefinition
            {
                id = "silver_arrow",
                displayName = "ALLOY SILVER",
                primaryColor = new Color(0.68f, 0.70f, 0.73f, 1f),
                accentColor = new Color(0.776f, 0.157f, 0.196f, 1f),
                metallic = 0.92f,
                smoothness = 0.88f
            },
            new PaintSwatchDefinition
            {
                id = "ivory_test_livery",
                displayName = "WINTER TEST IVORY",
                primaryColor = new Color(0.91f, 0.90f, 0.87f, 1f),
                accentColor = new Color(0.11f, 0.12f, 0.14f, 1f),
                metallic = 0.15f,
                smoothness = 0.82f
            }
        };

        private readonly List<SetupPresetDefinition> _presets = new List<SetupPresetDefinition>
        {
            new SetupPresetDefinition
            {
                id = "balanced_gp",
                displayName = "BALANCED GRAND PRIX",
                circuitFocus = "ALL-ROUND // SILVERSTONE",
                frontWingSpec = "32 DEG",
                rearWingSpec = "28 DEG",
                rideHeightSpec = "28 MM / 46 MM",
                brakeBiasSpec = "56.5% FRONT",
                differentialSpec = "60% ON / 52% OFF"
            },
            new SetupPresetDefinition
            {
                id = "low_drag_monza",
                displayName = "LOW DRAG TEMPLE",
                circuitFocus = "TOP SPEED // MONZA",
                frontWingSpec = "16 DEG",
                rearWingSpec = "14 DEG",
                rideHeightSpec = "24 MM / 40 MM",
                brakeBiasSpec = "58.0% FRONT",
                differentialSpec = "65% ON / 48% OFF"
            },
            new SetupPresetDefinition
            {
                id = "high_downforce",
                displayName = "HIGH DOWNFORCE APEX",
                circuitFocus = "CORNERING // SUZUKA",
                frontWingSpec = "40 DEG",
                rearWingSpec = "36 DEG",
                rideHeightSpec = "30 MM / 50 MM",
                brakeBiasSpec = "55.5% FRONT",
                differentialSpec = "55% ON / 54% OFF"
            }
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (presentationController == null)
            {
                presentationController = FindFirstObjectByType<CarPresentationController>(FindObjectsInactive.Include);
            }

            SaveData = SaveSystem.Load(GameConstants.SaveFileGarage, () => new GarageSaveData());
        }

        public void SetPresentationController(CarPresentationController controller)
        {
            presentationController = controller;
            ApplyCurrentSelectionToVehicle();
        }

        public void SelectCategory(GarageCategory category)
        {
            ActiveCategory = category;
            OnGarageStateChanged?.Invoke();
        }

        public void SelectPaint(string paintId)
        {
            SaveData.selectedPaintId = paintId;
            SaveSystem.Save(GameConstants.SaveFileGarage, SaveData);
            ApplyCurrentSelectionToVehicle();
            OnGarageStateChanged?.Invoke();
        }

        public void SelectFinish(PaintFinishType finish)
        {
            SaveData.selectedFinish = (int)finish;
            SaveSystem.Save(GameConstants.SaveFileGarage, SaveData);
            ApplyCurrentSelectionToVehicle();
            OnGarageStateChanged?.Invoke();
        }

        public void SelectSetupPreset(string presetId)
        {
            SaveData.selectedSetupId = presetId;
            SaveSystem.Save(GameConstants.SaveFileGarage, SaveData);
            ApplyCurrentSelectionToVehicle();
            OnGarageStateChanged?.Invoke();
        }

        public PaintSwatchDefinition GetSelectedPaint()
        {
            foreach (var s in _swatches)
            {
                if (s.id == SaveData.selectedPaintId) return s;
            }
            return _swatches[0];
        }

        public SetupPresetDefinition GetSelectedPreset()
        {
            foreach (var p in _presets)
            {
                if (p.id == SaveData.selectedSetupId) return p;
            }
            return _presets[0];
        }

        public void ToggleTurntable(bool active)
        {
            presentationController?.SetTurntableRotation(active);
        }

        public void ResetVehicleOrientation()
        {
            presentationController?.ResetOrientation();
        }

        private void ApplyCurrentSelectionToVehicle()
        {
            if (presentationController == null || !presentationController.HasMountedVehicle)
            {
                return;
            }

            presentationController.ApplyPaint(GetSelectedPaint(), (PaintFinishType)SaveData.selectedFinish);
            presentationController.ApplyPhysicsSetup(GetSelectedPreset());
        }
    }
}
