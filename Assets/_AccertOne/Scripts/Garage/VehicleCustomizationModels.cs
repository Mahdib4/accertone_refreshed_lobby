using System;
using UnityEngine;

namespace AccertOne.Garage
{
    public enum GarageCategory
    {
        PaintLivery = 0,
        Aerodynamics = 1,
        Suspension = 2,
        Braking = 3,
        TiresWheels = 4,
        Powertrain = 5,
        CarSetup = 6,
        VehicleInfo = 7
    }

    public enum PaintFinishType
    {
        GlossWorks = 0,
        SatinCarbon = 1,
        MetallicClear = 2
    }

    [Serializable]
    public class PaintSwatchDefinition
    {
        public string id;
        public string displayName;
        public Color primaryColor;
        public Color accentColor;
        public float metallic;
        public float smoothness;
    }

    [Serializable]
    public class SetupPresetDefinition
    {
        public string id;
        public string displayName;
        public string circuitFocus;
        public string frontWingSpec;
        public string rearWingSpec;
        public string rideHeightSpec;
        public string brakeBiasSpec;
        public string differentialSpec;
    }

    public interface IVehiclePhysicsSetup
    {
        void ApplySetupPreset(SetupPresetDefinition preset);
    }

    [Serializable]
    public class GarageSaveData
    {
        public string selectedPaintId = "accert_works_red";
        public int selectedFinish = (int)PaintFinishType.GlossWorks;
        public string selectedSetupId = "balanced_gp";
    }
}
