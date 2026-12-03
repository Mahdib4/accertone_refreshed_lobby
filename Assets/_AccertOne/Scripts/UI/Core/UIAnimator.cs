using System.Collections;
using AccertOne.Settings;
using UnityEngine;

namespace AccertOne.UI.Core
{
    public static class UIAnimator
    {
        public static bool IsReducedMotion =>
            SettingsManager.Instance != null &&
            SettingsManager.Instance.Applied != null &&
            SettingsManager.Instance.Applied.reducedMotion;

        public static float EaseOutCubic(float t)
        {
            float inv = 1f - Mathf.Clamp01(t);
            return 1f - inv * inv * inv;
        }

        public static float EaseOutQuart(float t)
        {
            float inv = 1f - Mathf.Clamp01(t);
            return 1f - inv * inv * inv * inv;
        }

        public static IEnumerator AnimateCanvasGroup(
            CanvasGroup group,
            RectTransform rect,
            float fromAlpha,
            float toAlpha,
            Vector2 fromOffset,
            Vector2 toOffset,
            float duration,
            bool deactivateOnZero = false)
        {
            if (group == null) yield break;

            if (IsReducedMotion || duration <= 0.01f)
            {
                group.alpha = toAlpha;
                if (rect != null) rect.anchoredPosition = toOffset;
                group.interactable = toAlpha > 0.5f;
                group.blocksRaycasts = toAlpha > 0.5f;
                if (deactivateOnZero && toAlpha <= 0.01f) group.gameObject.SetActive(false);
                yield break;
            }

            group.gameObject.SetActive(true);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = EaseOutQuart(elapsed / duration);
                group.alpha = Mathf.Lerp(fromAlpha, toAlpha, t);
                if (rect != null)
                {
                    rect.anchoredPosition = Vector2.Lerp(fromOffset, toOffset, t);
                }
                yield return null;
            }

            group.alpha = toAlpha;
            if (rect != null) rect.anchoredPosition = toOffset;
            group.interactable = toAlpha > 0.5f;
            group.blocksRaycasts = toAlpha > 0.5f;
            if (deactivateOnZero && toAlpha <= 0.01f)
            {
                group.gameObject.SetActive(false);
            }
        }
    }
}
