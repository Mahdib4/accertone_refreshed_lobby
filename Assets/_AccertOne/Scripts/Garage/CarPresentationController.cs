using UnityEngine;

namespace AccertOne.Garage
{
    /// <summary>
    /// Mounted on CarPresentationAnchor at the center of the hydraulic pit-lift bay (0,0,0).
    /// Intentionally starts EMPTY (defaultVehiclePrefab = null) until a car prefab is supplied later.
    /// When mounted, applies smooth presentation easing, optional turntable rotation, and live paint material changes.
    /// </summary>
    public class CarPresentationController : MonoBehaviour
    {
        [Header("Vehicle Dock (Leave Null for Empty Garage Bay)")]
        [SerializeField] private GameObject defaultVehiclePrefab;
        [SerializeField] private Transform turntablePivot;
        [SerializeField] private Renderer bayLedTrimRenderer;

        [Header("Presentation Motion")]
        [SerializeField] private float turntableSpeedDegPerSec = 5.5f;
        [SerializeField] private float mountIntroDuration = 0.85f;

        private GameObject _mountedInstance;
        private bool _turntableActive;
        private float _mountAnimTimer = -1f;
        private Vector3 _mountTargetScale = Vector3.one;
        private Material _ledMatInstance;

        public bool HasMountedVehicle => _mountedInstance != null;
        public string MountedVehicleName => _mountedInstance != null ? _mountedInstance.name : "NONE (EMPTY BAY)";

        private void Awake()
        {
            if (turntablePivot == null)
            {
                turntablePivot = transform;
            }

            if (bayLedTrimRenderer != null)
            {
                _ledMatInstance = bayLedTrimRenderer.material;
            }

            if (defaultVehiclePrefab != null)
            {
                MountVehicle(defaultVehiclePrefab, instant: false);
            }
        }

        private void Update()
        {
            if (_turntableActive && _mountedInstance != null && turntablePivot != null)
            {
                turntablePivot.Rotate(Vector3.up, turntableSpeedDegPerSec * Time.deltaTime, Space.Self);
            }

            if (_mountAnimTimer >= 0f && _mountedInstance != null)
            {
                _mountAnimTimer += Time.deltaTime;
                float t = Mathf.Clamp01(_mountAnimTimer / Mathf.Max(0.05f, mountIntroDuration));
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                _mountedInstance.transform.localPosition = new Vector3(0f, Mathf.Lerp(-0.08f, 0f, ease), 0f);
                _mountedInstance.transform.localScale = Vector3.Lerp(_mountTargetScale * 0.985f, _mountTargetScale, ease);
                if (t >= 1f)
                {
                    _mountAnimTimer = -1f;
                }
            }

            // Subtle standby pulse on the recessed pit-lift LED strips when bay is empty
            if (_ledMatInstance != null && _ledMatInstance.HasProperty("_EmissionColor"))
            {
                float pulse = HasMountedVehicle ? 1.15f : (0.75f + 0.35f * Mathf.Sin(Time.time * 1.4f));
                Color baseEmit = new Color(0.78f, 0.16f, 0.20f, 1f);
                _ledMatInstance.SetColor("_EmissionColor", baseEmit * (pulse * 2.2f));
            }
        }

        public void MountVehicle(GameObject vehiclePrefab, bool instant = false)
        {
            UnmountVehicle();
            if (vehiclePrefab == null)
            {
                return;
            }

            Transform parent = turntablePivot != null ? turntablePivot : transform;
            _mountedInstance = Instantiate(vehiclePrefab, parent);
            _mountedInstance.name = vehiclePrefab.name;
            _mountTargetScale = _mountedInstance.transform.localScale;
            _mountedInstance.transform.localRotation = Quaternion.identity;

            if (instant)
            {
                _mountedInstance.transform.localPosition = Vector3.zero;
                _mountAnimTimer = -1f;
            }
            else
            {
                _mountedInstance.transform.localPosition = new Vector3(0f, -0.08f, 0f);
                _mountAnimTimer = 0f;
            }
        }

        public void UnmountVehicle()
        {
            if (_mountedInstance != null)
            {
                Destroy(_mountedInstance);
                _mountedInstance = null;
            }
            _mountAnimTimer = -1f;
        }

        public void SetTurntableRotation(bool active)
        {
            _turntableActive = active;
        }

        public void ResetOrientation()
        {
            if (turntablePivot != null)
            {
                turntablePivot.localRotation = Quaternion.identity;
            }
        }

        public void ApplyPaint(PaintSwatchDefinition swatch, PaintFinishType finish)
        {
            if (_mountedInstance == null || swatch == null)
            {
                return;
            }

            float metallic = finish switch
            {
                PaintFinishType.SatinCarbon => Mathf.Clamp01(swatch.metallic * 0.5f),
                PaintFinishType.MetallicClear => Mathf.Max(0.75f, swatch.metallic),
                _ => swatch.metallic
            };

            float smoothness = finish switch
            {
                PaintFinishType.SatinCarbon => 0.42f,
                PaintFinishType.MetallicClear => 0.90f,
                _ => swatch.smoothness
            };

            var renderers = _mountedInstance.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                var mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null) continue;
                    string mName = m.name.ToLowerInvariant();
                    if (mName.Contains("paint") || mName.Contains("body") || mName.Contains("wing") || mName.Contains("chassis"))
                    {
                        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", swatch.primaryColor);
                        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
                        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
                    }
                    else if (mName.Contains("accent") || mName.Contains("trim"))
                    {
                        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", swatch.accentColor);
                    }
                }
            }
        }

        public void ApplyPhysicsSetup(SetupPresetDefinition preset)
        {
            if (_mountedInstance == null || preset == null)
            {
                return;
            }

            var receiver = _mountedInstance.GetComponentInChildren<IVehiclePhysicsSetup>();
            receiver?.ApplySetupPreset(preset);
        }
    }
}
