using System.Collections.Generic;
using AccertOne.Core;
using AccertOne.Garage;
using AccertOne.Lobby;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AccertOne.UI.Screens
{
    public class GarageScreenView : BaseScreenView
    {
        [SerializeField] private TMP_Text bayStatusBanner;
        [SerializeField] private TMP_Text categoryTitle;
        [SerializeField] private TMP_Text categoryBody;
        [SerializeField] private RectTransform detailListRoot;
        [SerializeField] private ScrollRect detailScrollRect;
        [SerializeField] private List<MotorsportButton> categoryButtons = new List<MotorsportButton>();
        [SerializeField] private MotorsportButton turntableBtn;

        private bool _turntableOn;
        private AccertUIAssets _assets;

        public override LobbyScreenId ScreenId => LobbyScreenId.Garage;

        public void BuildUI(AccertUIAssets assets)
        {
            _assets = assets;
            var root = AccertUIFactory.StretchFull("Screen_Garage", transform);
            contentRect = root;
            canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
            slideOffset = new Vector2(-18f, 0f);

            // Header
            AccertUIFactory.CreateHeaderBar(root, "GARAGE // BAY 01", "DRAG CENTER VIEW TO ORBIT  |  SCROLL TO ZOOM", assets, out var backBtn, out _);
            backBtn.onClick.AddListener(() => NavigationManager.Instance?.GoBack());

            // Left Customization Category Rail (8 modules)
            var leftRail = AccertUIFactory.CreateRect("CategoryRail", root, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(48, -250), new Vector2(316, 260));
            var vlg = leftRail.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 7f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var cats = new (GarageCategory cat, string label, string icon)[]
            {
                (GarageCategory.PaintLivery, "PAINT & LIVERY", "Icon_Paint"),
                (GarageCategory.Aerodynamics, "AERODYNAMICS", "Icon_Aero"),
                (GarageCategory.Suspension, "SUSPENSION", "Icon_Suspension"),
                (GarageCategory.Braking, "BRAKING SYSTEM", "Icon_Brakes"),
                (GarageCategory.TiresWheels, "TIRES & WHEELS", "Icon_Tires"),
                (GarageCategory.Powertrain, "POWERTRAIN", "Icon_Engine"),
                (GarageCategory.CarSetup, "CAR SETUP", "Icon_Setup"),
                (GarageCategory.VehicleInfo, "VEHICLE INFO", "Icon_Info"),
            };

            categoryButtons.Clear();
            foreach (var c in cats)
            {
                var btn = AccertUIFactory.CreateButton("Cat_" + c.cat, leftRail, c.label, assets, primary: false, fontSize: 15f, icon: assets.GetSprite(c.icon));
                var brt = btn.GetComponent<RectTransform>();
                brt.sizeDelta = new Vector2(268, 52);
                GarageCategory cap = c.cat;
                btn.onClick.AddListener(() => SelectCategory(cap));
                categoryButtons.Add(btn);
            }

            // Bottom-Center Camera Preset Strip (Front / 3-4 / Side / Rear / Wheel / Turntable)
            var camBar = AccertUIFactory.CreateRect("CameraPresetBar", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-340, 32), new Vector2(340, 84));
            AccertUIFactory.AddImage(camBar, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.88f), Image.Type.Sliced);
            var hlg = camBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 6, 6);
            hlg.spacing = 8f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            var camPresets = new (string label, LobbyCameraMode mode)[]
            {
                ("3/4 HERO", LobbyCameraMode.GarageOverview),
                ("FRONT", LobbyCameraMode.GarageFront),
                ("SIDE", LobbyCameraMode.GarageSide),
                ("REAR", LobbyCameraMode.GarageRear),
                ("WHEEL", LobbyCameraMode.GarageWheel),
                ("TOP", LobbyCameraMode.GarageTop),
            };
            foreach (var cp in camPresets)
            {
                var b = AccertUIFactory.CreateButton("Cam_" + cp.label, camBar, cp.label, assets, primary: false, fontSize: 12f);
                LobbyCameraMode m = cp.mode;
                b.onClick.AddListener(() => FindFirstObjectByType<LobbyCameraController>()?.SetMode(m));
            }

            turntableBtn = AccertUIFactory.CreateButton("Cam_Spin", camBar, "ROTATE", assets, primary: false, fontSize: 12f);
            turntableBtn.onClick.AddListener(() =>
            {
                _turntableOn = !_turntableOn;
                turntableBtn.SetSelected(_turntableOn);
                GarageManager.Instance?.ToggleTurntable(_turntableOn);
            });

            // Right Context Panel (kept compact at 410px so center bay stays open)
            var rightPanel = AccertUIFactory.CreateRect("GarageDetailPanel", root, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-462, -260), new Vector2(-48, 260));
            AccertUIFactory.AddImage(rightPanel, assets.panelChamfer, AccertTheme.WithAlpha(AccertTheme.CharcoalSurface, 0.92f), Image.Type.Sliced);
            var rRed = AccertUIFactory.CreateRect("TopAccent", rightPanel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -3), new Vector2(0, 0));
            AccertUIFactory.AddImage(rRed, null, AccertTheme.RacingRed);

            var statusRt = AccertUIFactory.CreateRect("StatusBanner", rightPanel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(22, -52), new Vector2(-22, -16));
            bayStatusBanner = AccertUIFactory.AddText("BannerTxt", statusRt, "BAY 01 STATUS: EMPTY BAY", assets.fontMono, 12f, AccertTheme.RacingRed);

            var ctRt = AccertUIFactory.CreateRect("CatTitle", rightPanel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(22, -92), new Vector2(-22, -52));
            categoryTitle = AccertUIFactory.AddText("TitleTxt", ctRt, "PAINT & LIVERY", assets.fontDisplayItalic, 24f, AccertTheme.TextPrimary);

            var cbRt = AccertUIFactory.CreateRect("CatBody", rightPanel, new Vector2(0, 1), new Vector2(1, 1), new Vector2(22, -158), new Vector2(-22, -94));
            categoryBody = AccertUIFactory.AddText("BodyTxt", cbRt, "", assets.fontBodyRegular, 14f, AccertTheme.TextSecondary, TextAlignmentOptions.TopLeft, wordWrap: true);

            var listArea = AccertUIFactory.CreateRect("DetailListArea", rightPanel, new Vector2(0, 0), new Vector2(1, 1), new Vector2(18, 18), new Vector2(-18, -174));
            detailScrollRect = AccertUIFactory.CreateVerticalScroll("DetailScroll", listArea, assets, out detailListRoot);
        }

        protected override void OnBeforeShow()
        {
            if (_assets == null) _assets = AccertUIAssets.Instance;
            RefreshView();
        }

        private void SelectCategory(GarageCategory cat)
        {
            GarageManager.Instance?.SelectCategory(cat);
            var cam = FindFirstObjectByType<LobbyCameraController>();
            if (cam != null)
            {
                LobbyCameraMode focus = cat switch
                {
                    GarageCategory.Aerodynamics => LobbyCameraMode.GarageFront,
                    GarageCategory.TiresWheels => LobbyCameraMode.GarageWheel,
                    GarageCategory.Braking => LobbyCameraMode.GarageWheel,
                    GarageCategory.Powertrain => LobbyCameraMode.GarageRear,
                    GarageCategory.VehicleInfo => LobbyCameraMode.GarageSide,
                    _ => LobbyCameraMode.GarageOverview
                };
                cam.SetMode(focus);
            }
            RefreshView();
        }

        private void RefreshView()
        {
            if (GarageManager.Instance == null || _assets == null) return;
            var gm = GarageManager.Instance;
            bool hasCar = gm.HasMountedVehicle;
            var cat = gm.ActiveCategory;

            for (int i = 0; i < categoryButtons.Count; i++)
            {
                categoryButtons[i].SetSelected(i == (int)cat);
            }

            bayStatusBanner.text = hasCar
                ? $"CHASSIS: {gm.MountedVehicleName.ToUpperInvariant()}"
                : "BAY 01: EMPTY STAND // READY FOR CHASSIS";

            for (int i = detailListRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(detailListRoot.GetChild(i).gameObject);
            }

            if (cat == GarageCategory.PaintLivery)
            {
                categoryTitle.text = "PAINT & LIVERY";
                categoryBody.text = hasCar
                    ? "Select team finish and primary bodywork paint. Applied directly to mounted vehicle materials."
                    : "No vehicle is mounted in Bay 01 yet. Your chosen works paint & finish are saved locally and auto-apply when a car prefab is mounted.";

                foreach (var sw in gm.Swatches)
                {
                    bool sel = gm.SaveData.selectedPaintId == sw.id;
                    var row = AccertUIFactory.CreateRect("Swatch_" + sw.id, detailListRoot, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 50));
                    var bg = AccertUIFactory.AddImage(row, _assets.panelChamfer, sel ? AccertTheme.Gunmetal : AccertTheme.CharcoalElevated, Image.Type.Sliced, raycast: true);
                    var chip = AccertUIFactory.CreateRect("Chip", row, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, -13), new Vector2(38, 13));
                    AccertUIFactory.AddImage(chip, null, sw.primaryColor);
                    var txtRt = AccertUIFactory.CreateRect("Txt", row, Vector2.zero, Vector2.one, new Vector2(50, 0), new Vector2(-14, 0));
                    AccertUIFactory.AddText("Name", txtRt, sw.displayName, _assets.fontBodySemiBold, 14f, AccertTheme.TextPrimary);

                    var b = row.gameObject.AddComponent<MotorsportButton>();
                    b.Configure(bg, null, AccertTheme.CharcoalElevated, AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.WarmSteel, AccertTheme.TextPrimary);
                    b.SetSelected(sel);
                    string id = sw.id;
                    b.onClick.AddListener(() => { gm.SelectPaint(id); RefreshView(); });
                }
            }
            else if (cat == GarageCategory.CarSetup)
            {
                categoryTitle.text = "CAR SETUP PRESETS";
                categoryBody.text = "Modular setup contract (IVehiclePhysicsSetup). Select a baseline balance profile; live physics sliders remain hidden until vehicle physics are attached.";
                foreach (var p in gm.Presets)
                {
                    bool sel = gm.SaveData.selectedSetupId == p.id;
                    var row = AccertUIFactory.CreateRect("Preset_" + p.id, detailListRoot, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 74));
                    var bg = AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.CharcoalElevated, Image.Type.Sliced, raycast: true);
                    var tRt = AccertUIFactory.CreateRect("Title", row, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(16, 0), new Vector2(-16, -6));
                    AccertUIFactory.AddText("T", tRt, p.displayName, _assets.fontHeadingBold, 15f, AccertTheme.TextPrimary);
                    var dRt = AccertUIFactory.CreateRect("Sub", row, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(16, 6), new Vector2(-16, 0));
                    AccertUIFactory.AddText("D", dRt, $"{p.circuitFocus}  |  WING {p.frontWingSpec}/{p.rearWingSpec}  |  BIAS {p.brakeBiasSpec}", _assets.fontMono, 11f, AccertTheme.TextSecondary);

                    var b = row.gameObject.AddComponent<MotorsportButton>();
                    b.Configure(bg, null, AccertTheme.CharcoalElevated, AccertTheme.Gunmetal, AccertTheme.RacingRed, AccertTheme.WarmSteel, AccertTheme.TextPrimary);
                    b.SetSelected(sel);
                    string pid = p.id;
                    b.onClick.AddListener(() => { gm.SelectSetupPreset(pid); RefreshView(); });
                }
            }
            else
            {
                categoryTitle.text = cat.ToString().ToUpperInvariant();
                categoryBody.text = hasCar
                    ? "Hardware inspection module active for mounted chassis."
                    : "Bay 01 currently has no chassis mounted. Modular slot ready — fake performance sliders are intentionally omitted until real vehicle physics components exist.";
                AddSpecCard("SLOT STATUS", hasCar ? "VEHICLE MOUNTED" : "AWAITING CAR PREFAB (EMPTY BAY)");
                AddSpecCard("ANCHOR TRANSFORM", "CarPresentationAnchor (0.00, 0.00, 0.00)");
                AddSpecCard("PHYSICS INTERFACE", "IVehiclePhysicsSetup // MODULAR CONTRACT READY");
                AddSpecCard("ACTIVE PRESET", gm.GetSelectedPreset().displayName);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(detailListRoot);
            if (detailScrollRect != null) detailScrollRect.verticalNormalizedPosition = 1f;
        }

        private void AddSpecCard(string key, string val)
        {
            var row = AccertUIFactory.CreateRect("Spec_" + key, detailListRoot, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 58));
            AccertUIFactory.AddImage(row, _assets.panelChamfer, AccertTheme.ObsidianBg, Image.Type.Sliced);
            var kRt = AccertUIFactory.CreateRect("K", row, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(14, 0), new Vector2(-14, -4));
            AccertUIFactory.AddText("KT", kRt, key, _assets.fontMono, 11f, AccertTheme.TextSecondary);
            var vRt = AccertUIFactory.CreateRect("V", row, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(14, 6), new Vector2(-14, 0));
            AccertUIFactory.AddText("VT", vRt, val, _assets.fontBodySemiBold, 14f, AccertTheme.TextPrimary);
        }
    }
}
