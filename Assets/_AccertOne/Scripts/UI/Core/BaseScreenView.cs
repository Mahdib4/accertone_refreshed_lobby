using System.Collections;
using AccertOne.Navigation;
using UnityEngine;

namespace AccertOne.UI.Core
{
    public abstract class BaseScreenView : MonoBehaviour, IScreenView
    {
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected RectTransform contentRect;
        [SerializeField] protected float transitionDuration = 0.24f;
        [SerializeField] protected Vector2 slideOffset = new Vector2(0f, -16f);

        private Coroutine _animRoutine;
        private Vector2 _restPos;
        private bool _capturedRest;

        public abstract LobbyScreenId ScreenId { get; }

        protected virtual void Awake()
        {
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            if (contentRect == null) contentRect = GetComponent<RectTransform>();
            CaptureRestPos();
        }

        private void CaptureRestPos()
        {
            if (!_capturedRest && contentRect != null)
            {
                _restPos = contentRect.anchoredPosition;
                _capturedRest = true;
            }
        }

        public virtual void Show(bool instant = false)
        {
            CaptureRestPos();
            gameObject.SetActive(true);
            OnBeforeShow();

            if (_animRoutine != null) StopCoroutine(_animRoutine);
            if (instant || !gameObject.activeInHierarchy)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                if (contentRect != null) contentRect.anchoredPosition = _restPos;
                return;
            }

            _animRoutine = StartCoroutine(UIAnimator.AnimateCanvasGroup(
                canvasGroup,
                contentRect,
                0f,
                1f,
                _restPos + slideOffset,
                _restPos,
                transitionDuration,
                deactivateOnZero: false));
        }

        public virtual void Hide(bool instant = false)
        {
            CaptureRestPos();
            if (_animRoutine != null) StopCoroutine(_animRoutine);

            if (instant || !gameObject.activeInHierarchy)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
                gameObject.SetActive(false);
                return;
            }

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            _animRoutine = StartCoroutine(UIAnimator.AnimateCanvasGroup(
                canvasGroup,
                contentRect,
                canvasGroup.alpha,
                0f,
                contentRect != null ? contentRect.anchoredPosition : _restPos,
                _restPos + slideOffset * 0.5f,
                transitionDuration * 0.75f,
                deactivateOnZero: true));
        }

        public virtual bool HandleBackRequest() => false;

        protected virtual void OnBeforeShow() { }
    }
}
