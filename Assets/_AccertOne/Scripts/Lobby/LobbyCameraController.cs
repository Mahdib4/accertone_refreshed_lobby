using AccertOne.Navigation;
using AccertOne.Settings;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AccertOne.Lobby
{
    public enum LobbyCameraMode
    {
        Intro = 0,
        Home = 1,
        GarageOverview = 2,
        GarageFront = 3,
        GarageSide = 4,
        GarageRear = 5,
        GarageWheel = 6,
        GarageTop = 7,
        OverlayBlurred = 8
    }

    public class LobbyCameraController : MonoBehaviour
    {
        [Header("Camera References")]
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Transform lookPivot;

        [Header("Damping")]
        [SerializeField] private float positionSmooth = 5.5f;
        [SerializeField] private float rotationSmooth = 6.5f;
        [SerializeField] private float fovSmooth = 6.0f;

        private LobbyCameraMode _mode = LobbyCameraMode.Intro;
        private Vector3 _basePos;
        private Vector3 _baseLook;
        private float _baseFov = 42f;

        private float _orbitYawOffset;
        private float _orbitPitchOffset;
        private float _zoomOffset;
        private bool _reducedMotion;
        private float _introTimer;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            ApplyModeInstant(LobbyCameraMode.Intro);
        }

        private void OnEnable()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.OnSettingsApplied += HandleSettings;
                _reducedMotion = SettingsManager.Instance.Applied?.reducedMotion ?? false;
            }
        }

        private void OnDisable()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.OnSettingsApplied -= HandleSettings;
            }
        }

        private void HandleSettings(SettingsData s)
        {
            _reducedMotion = s != null && s.reducedMotion;
        }

        public void SetMode(LobbyCameraMode mode, bool instant = false)
        {
            _mode = mode;
            if (mode != LobbyCameraMode.GarageOverview)
            {
                _orbitYawOffset = 0f;
                _orbitPitchOffset = 0f;
                _zoomOffset = 0f;
            }

            ResolvePose(mode, out _basePos, out _baseLook, out _baseFov);
            if (instant && targetCamera != null)
            {
                targetCamera.transform.position = _basePos;
                targetCamera.transform.rotation = Quaternion.LookRotation((_baseLook - _basePos).normalized, Vector3.up);
                targetCamera.fieldOfView = _baseFov;
            }
        }

        public void ApplyModeInstant(LobbyCameraMode mode)
        {
            SetMode(mode, instant: true);
        }

        public void UpdateForScreen(LobbyScreenId screen)
        {
            switch (screen)
            {
                case LobbyScreenId.Home:
                    SetMode(LobbyCameraMode.Home);
                    break;
                case LobbyScreenId.Garage:
                    SetMode(LobbyCameraMode.GarageOverview);
                    break;
                default:
                    SetMode(LobbyCameraMode.OverlayBlurred);
                    break;
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                return;
            }

            if (_mode == LobbyCameraMode.Intro)
            {
                _introTimer += Time.deltaTime;
                if (_introTimer >= 0.45f)
                {
                    SetMode(LobbyCameraMode.Home);
                }
            }

            Vector3 desiredPos = _basePos;
            Vector3 desiredLook = _baseLook;

            // Subtle parallax & workshop breathing on Home screen
            if ((_mode == LobbyCameraMode.Home || _mode == LobbyCameraMode.OverlayBlurred) && !_reducedMotion)
            {
                float breath = Mathf.Sin(Time.time * 0.45f) * 0.045f;
                desiredPos += new Vector3(breath, Mathf.Sin(Time.time * 0.35f) * 0.02f, 0f);

                if (Mouse.current != null)
                {
                    Vector2 mp = Mouse.current.position.ReadValue();
                    float nx = Mathf.Clamp((mp.x / Mathf.Max(1f, Screen.width)) - 0.5f, -0.5f, 0.5f);
                    float ny = Mathf.Clamp((mp.y / Mathf.Max(1f, Screen.height)) - 0.5f, -0.5f, 0.5f);
                    desiredPos += new Vector3(nx * 0.24f, ny * 0.10f, 0f);
                }
            }

            // Interactive orbit + zoom in Garage mode (when pointer is not dragging UI)
            if (IsGarageMode(_mode))
            {
                HandleGarageOrbitInput();
                Vector3 pivot = _baseLook;
                Vector3 offset = _basePos - pivot;
                Quaternion orbitRot = Quaternion.Euler(_orbitPitchOffset, _orbitYawOffset, 0f);
                offset = orbitRot * offset;
                float dist = Mathf.Clamp(offset.magnitude + _zoomOffset, 3.2f, 9.5f);
                desiredPos = pivot + offset.normalized * dist;
                desiredPos.y = Mathf.Max(0.45f, desiredPos.y);
            }

            float posLerp = 1f - Mathf.Exp(-positionSmooth * Time.unscaledDeltaTime);
            float rotLerp = 1f - Mathf.Exp(-rotationSmooth * Time.unscaledDeltaTime);
            float fovLerp = 1f - Mathf.Exp(-fovSmooth * Time.unscaledDeltaTime);

            targetCamera.transform.position = Vector3.Lerp(targetCamera.transform.position, desiredPos, posLerp);
            Quaternion targetRot = Quaternion.LookRotation((desiredLook - targetCamera.transform.position).normalized, Vector3.up);
            targetCamera.transform.rotation = Quaternion.Slerp(targetCamera.transform.rotation, targetRot, rotLerp);
            targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, _baseFov, fovLerp);
        }

        private void HandleGarageOrbitInput()
        {
            if (Mouse.current == null)
            {
                return;
            }

            // Orbit only if cursor is in the central 3D viewport band (avoid stealing left/right UI panel drags)
            Vector2 pos = Mouse.current.position.ReadValue();
            float normX = pos.x / Mathf.Max(1f, Screen.width);
            if (normX > 0.24f && normX < 0.76f)
            {
                if (Mouse.current.leftButton.isPressed)
                {
                    Vector2 delta = Mouse.current.delta.ReadValue();
                    _orbitYawOffset = Mathf.Clamp(_orbitYawOffset + delta.x * 0.18f, -65f, 65f);
                    _orbitPitchOffset = Mathf.Clamp(_orbitPitchOffset - delta.y * 0.10f, -12f, 22f);
                }

                float scrollY = Mouse.current.scroll.ReadValue().y;
                if (Mathf.Abs(scrollY) > 0.01f)
                {
                    _zoomOffset = Mathf.Clamp(_zoomOffset - Mathf.Sign(scrollY) * 0.35f, -2.0f, 2.2f);
                }
            }
        }

        private static bool IsGarageMode(LobbyCameraMode m)
        {
            return m == LobbyCameraMode.GarageOverview ||
                   m == LobbyCameraMode.GarageFront ||
                   m == LobbyCameraMode.GarageSide ||
                   m == LobbyCameraMode.GarageRear ||
                   m == LobbyCameraMode.GarageWheel ||
                   m == LobbyCameraMode.GarageTop;
        }

        private void ResolvePose(LobbyCameraMode mode, out Vector3 pos, out Vector3 look, out float fov)
        {
            Vector3 anchor = lookPivot != null ? lookPivot.position : Vector3.zero;
            switch (mode)
            {
                case LobbyCameraMode.Intro:
                    pos = anchor + new Vector3(2.45f, 2.15f, -7.45f);
                    look = anchor + new Vector3(-0.35f, 1.45f, 2.2f);
                    fov = 48f;
                    break;
                case LobbyCameraMode.Home:
                    pos = anchor + new Vector3(1.85f, 1.88f, -6.55f);
                    look = anchor + new Vector3(-0.35f, 1.38f, 2.2f);
                    fov = 46f;
                    break;
                case LobbyCameraMode.GarageOverview:
                    pos = anchor + new Vector3(-3.65f, 1.38f, -4.15f);
                    look = anchor + new Vector3(0.0f, 0.55f, 0.0f);
                    fov = 38f;
                    break;
                case LobbyCameraMode.GarageFront:
                    pos = anchor + new Vector3(-4.6f, 1.05f, -1.25f);
                    look = anchor + new Vector3(-0.3f, 0.45f, 0.0f);
                    fov = 34f;
                    break;
                case LobbyCameraMode.GarageSide:
                    pos = anchor + new Vector3(0.0f, 1.20f, -4.55f);
                    look = anchor + new Vector3(0.0f, 0.55f, 0.0f);
                    fov = 36f;
                    break;
                case LobbyCameraMode.GarageRear:
                    pos = anchor + new Vector3(4.3f, 1.25f, -2.1f);
                    look = anchor + new Vector3(0.2f, 0.50f, 0.0f);
                    fov = 35f;
                    break;
                case LobbyCameraMode.GarageWheel:
                    pos = anchor + new Vector3(-1.85f, 0.72f, -2.75f);
                    look = anchor + new Vector3(-1.35f, 0.35f, -0.75f);
                    fov = 32f;
                    break;
                case LobbyCameraMode.GarageTop:
                    pos = anchor + new Vector3(-0.4f, 4.10f, -2.6f);
                    look = anchor + new Vector3(0.0f, 0.2f, 0.0f);
                    fov = 44f;
                    break;
                case LobbyCameraMode.OverlayBlurred:
                default:
                    pos = anchor + new Vector3(0.0f, 1.85f, -6.9f);
                    look = anchor + new Vector3(0.0f, 1.50f, 2.5f);
                    fov = 46f;
                    break;
            }
        }
    }
}
