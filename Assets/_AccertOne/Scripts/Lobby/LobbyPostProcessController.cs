using AccertOne.Navigation;
using AccertOne.Settings;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AccertOne.Lobby
{
    public class LobbyPostProcessController : MonoBehaviour
    {
        [SerializeField] private Volume globalVolume;
        [SerializeField] private float blurTransitionSpeed = 7.0f;

        private DepthOfField _dof;
        private ColorAdjustments _colorAdj;
        private float _targetBlurWeight;
        private float _currentBlurWeight;

        private void Awake()
        {
            if (globalVolume == null)
            {
                globalVolume = FindFirstObjectByType<Volume>(FindObjectsInactive.Include);
            }

            if (globalVolume != null && globalVolume.profile != null)
            {
                globalVolume.profile.TryGet(out _dof);
                globalVolume.profile.TryGet(out _colorAdj);
            }
        }

        private void OnEnable()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.OnBrightnessChanged += HandleBrightness;
                if (SettingsManager.Instance.Applied != null)
                {
                    HandleBrightness(SettingsManager.Instance.Applied.brightness);
                }
            }
        }

        private void OnDisable()
        {
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.OnBrightnessChanged -= HandleBrightness;
            }
        }

        private void HandleBrightness(float evOffset)
        {
            if (_colorAdj != null)
            {
                _colorAdj.active = true;
                _colorAdj.postExposure.overrideState = true;
                _colorAdj.postExposure.value = evOffset;
            }
        }

        public void UpdateForScreen(LobbyScreenId screen)
        {
            bool shouldBlur = screen != LobbyScreenId.Home && screen != LobbyScreenId.Garage;
            _targetBlurWeight = shouldBlur ? 1f : 0f;
        }

        private void Update()
        {
            if (_dof == null)
            {
                return;
            }

            _currentBlurWeight = Mathf.Lerp(_currentBlurWeight, _targetBlurWeight, 1f - Mathf.Exp(-blurTransitionSpeed * Time.unscaledDeltaTime));
            bool active = _currentBlurWeight > 0.02f;
            _dof.active = active;
            if (active)
            {
                _dof.mode.overrideState = true;
                _dof.mode.value = DepthOfFieldMode.Bokeh;
                _dof.focusDistance.overrideState = true;
                _dof.focusDistance.value = 1.6f;
                _dof.focalLength.overrideState = true;
                _dof.focalLength.value = Mathf.Lerp(14f, 68f, _currentBlurWeight);
                _dof.aperture.overrideState = true;
                _dof.aperture.value = Mathf.Lerp(12f, 3.2f, _currentBlurWeight);
            }
        }
    }
}
