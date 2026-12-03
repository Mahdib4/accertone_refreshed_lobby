using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AccertOne.UI.Core
{
    [DefaultExecutionOrder(-50)]
    public class AccertUIAssets : MonoBehaviour
    {
        private static AccertUIAssets _instance;
        public static AccertUIAssets Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<AccertUIAssets>(FindObjectsInactive.Include);
                }
                return _instance;
            }
        }

        [Header("Fonts")]
        public TMP_FontAsset fontDisplayItalic;
        public TMP_FontAsset fontDisplayBlack;
        public TMP_FontAsset fontHeadingBold;
        public TMP_FontAsset fontBodySemiBold;
        public TMP_FontAsset fontBodyRegular;
        public TMP_FontAsset fontMono;

        [Header("UI Sprites")]
        public Sprite panelChamfer;
        public Sprite panelOutline;
        public Sprite buttonPrimary;
        public Sprite buttonSecondary;
        public Sprite navTabAngled;
        public Sprite cardGlass;
        public Sprite pill;
        public Sprite gradientBottom;
        public Sprite gradientSide;
        public Sprite logoMark;

        [Header("Sprites By Key")]
        public List<NamedSprite> namedSprites = new List<NamedSprite>();

        [System.Serializable]
        public class NamedSprite
        {
            public string key;
            public Sprite sprite;
        }

        private readonly Dictionary<string, Sprite> _lookup = new Dictionary<string, Sprite>();

        private void Awake()
        {
            _instance = this;
            BuildLookup();
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        public void BuildLookup()
        {
            _lookup.Clear();
            foreach (var ns in namedSprites)
            {
                if (!string.IsNullOrEmpty(ns.key) && ns.sprite != null)
                {
                    _lookup[ns.key] = ns.sprite;
                }
            }
        }

        public Sprite GetSprite(string key)
        {
            if (_lookup.Count == 0) BuildLookup();
            return _lookup.TryGetValue(key, out var sp) ? sp : null;
        }
    }
}
