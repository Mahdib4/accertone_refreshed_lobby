using AccertOne.Audio;
using AccertOne.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AccertOne.UI.Core
{
    public class MotorsportButton : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerClickHandler
    {
        [SerializeField] private Graphic targetBackground;
        [SerializeField] private Graphic accentBar;
        [SerializeField] private RectTransform zoomTarget;

        [SerializeField] private Color normalColor = new Color(0.14f, 0.15f, 0.18f, 0.94f);
        [SerializeField] private Color hoverColor = new Color(0.22f, 0.24f, 0.28f, 0.98f);
        [SerializeField] private Color pressedColor = new Color(0.11f, 0.12f, 0.14f, 1f);
        [SerializeField] private Color selectedColor = new Color(0.776f, 0.157f, 0.196f, 1f);

        [SerializeField] private Color accentNormalColor = new Color(0.30f, 0.32f, 0.36f, 0.7f);
        [SerializeField] private Color accentActiveColor = new Color(0.776f, 0.157f, 0.196f, 1f);

        [SerializeField] private float hoverScale = 1.022f;
        [SerializeField] private float imageHoverScale = 1.055f;
        [SerializeField] private float tweenSpeed = 14f;
        [SerializeField] private bool playClickSound = true;

        public UnityEvent onClick = new UnityEvent();

        private bool _hovered;
        private bool _pressed;
        private bool _selected;
        private bool _interactable = true;
        private Vector3 _baseScale = Vector3.one;

        public bool Interactable
        {
            get => _interactable;
            set
            {
                _interactable = value;
                if (!_interactable)
                {
                    _hovered = false;
                    _pressed = false;
                }
            }
        }

        private void Awake()
        {
            _baseScale = transform.localScale;
            ApplyVisualInstant();
        }

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            transform.localScale = _baseScale;
            if (zoomTarget != null) zoomTarget.localScale = Vector3.one;
        }

        public void Configure(
            Graphic bg,
            Graphic accent,
            Color normal,
            Color hover,
            Color selected,
            Color accentNormal,
            Color accentActive,
            float scaleOnHover = 1.022f,
            RectTransform imageZoom = null,
            bool clickAudio = true)
        {
            targetBackground = bg;
            accentBar = accent;
            normalColor = normal;
            hoverColor = hover;
            pressedColor = AccertTheme.ObsidianBg;
            selectedColor = selected;
            accentNormalColor = accentNormal;
            accentActiveColor = accentActive;
            hoverScale = scaleOnHover;
            zoomTarget = imageZoom;
            playClickSound = clickAudio;
            ApplyVisualInstant();
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            ApplyVisualInstant();
        }

        private void Update()
        {
            float dt = 1f - Mathf.Exp(-tweenSpeed * Time.unscaledDeltaTime);
            float scaleMul = 1f;
            if (!UIAnimator.IsReducedMotion && _interactable)
            {
                if (_pressed) scaleMul = 0.985f;
                else if (_hovered) scaleMul = hoverScale;
            }

            transform.localScale = Vector3.Lerp(transform.localScale, _baseScale * scaleMul, dt);

            if (zoomTarget != null && !UIAnimator.IsReducedMotion)
            {
                float iz = _hovered && _interactable ? imageHoverScale : 1f;
                zoomTarget.localScale = Vector3.Lerp(zoomTarget.localScale, Vector3.one * iz, dt * 0.7f);
            }

            if (targetBackground != null)
            {
                Color c = ResolveBgColor();
                targetBackground.color = Color.Lerp(targetBackground.color, c, dt);
            }

            if (accentBar != null)
            {
                Color ac = (_selected || _hovered) ? accentActiveColor : accentNormalColor;
                accentBar.color = Color.Lerp(accentBar.color, ac, dt);
            }
        }

        private Color ResolveBgColor()
        {
            if (!_interactable) return AccertTheme.WithAlpha(normalColor, normalColor.a * 0.45f);
            if (_pressed) return pressedColor;
            if (_selected) return _hovered ? Color.Lerp(selectedColor, Color.white, 0.12f) : selectedColor;
            if (_hovered) return hoverColor;
            return normalColor;
        }

        private void ApplyVisualInstant()
        {
            if (targetBackground != null) targetBackground.color = ResolveBgColor();
            if (accentBar != null) accentBar.color = (_selected || _hovered) ? accentActiveColor : accentNormalColor;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_interactable) return;
            _hovered = true;
            AudioManager.Instance?.PlayHover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            _pressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_interactable || eventData.button != PointerEventData.InputButton.Left) return;
            _pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _pressed = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactable || eventData.button != PointerEventData.InputButton.Left) return;
            if (playClickSound) AudioManager.Instance?.PlaySelect();
            onClick?.Invoke();
        }
    }
}
