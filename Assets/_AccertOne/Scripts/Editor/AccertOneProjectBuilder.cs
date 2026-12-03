using System;
using System.Collections.Generic;
using System.IO;
using AccertOne.Audio;
using AccertOne.Core;
using AccertOne.Garage;
using AccertOne.Lobby;
using AccertOne.Navigation;
using AccertOne.UI.Core;
using AccertOne.UI.Screens;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AccertOne.EditorTools
{
    public static class AccertOneProjectBuilder
    {
        private const string BasePath = "Assets/_AccertOne";
        private const string ArtPath = BasePath + "/Art";
        private const string MatPath = ArtPath + "/Materials";
        private const string EnvPath = ArtPath + "/Environment";
        private const string FontPath = ArtPath + "/Fonts";
        private const string AudioPath = BasePath + "/Audio";
        private const string SettingsPath = BasePath + "/Settings";
        private const string ScenesPath = BasePath + "/Scenes";

        [MenuItem("AccertOne/1. Ensure TMP Essentials")]
        public static void EnsureTmpEssentials()
        {
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
            {
                PlayerSettings.colorSpace = ColorSpace.Linear;
            }
            PlayerSettings.companyName = "Accert Motorsport";
            PlayerSettings.productName = "Accert one";

            string tmpSettings = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), tmpSettings)))
            {
                string pkg = Path.GetFullPath("Library/PackageCache/com.unity.ugui@0f30cee369f3/Package Resources/TMP Essential Resources.unitypackage");
                if (File.Exists(pkg))
                {
                    AssetDatabase.ImportPackage(pkg, false);
                    Debug.Log("[AccertOneBuilder] Imported TMP Essential Resources.");
                }
            }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("AccertOne/2. Configure Assets & Materials")]
        public static void ConfigureAssetsAndMaterials()
        {
            ConfigureAllTextures();
            CreateTmpFonts();
            var mats = CreateAllMaterials();
            ConfigureFbxImporters(mats);
            ConfigureUrpAndPostProcess();
            AssetDatabase.SaveAssets();
            Debug.Log("[AccertOneBuilder] Configured textures, TMP fonts, materials, FBXs, and URP.");
        }

        [MenuItem("AccertOne/3. Build Complete Scenes & Bake")]
        public static void BuildScenesAndBake()
        {
            var uiAssetsData = CollectUiAssetsData();
            BuildMainLobbyScene(uiAssetsData);
            BuildBootstrapScene(uiAssetsData);
            UpdateBuildSettings();
            EditorSceneManager.OpenScene(ScenesPath + "/MainLobby.unity", OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("[AccertOneBuilder] MainLobby and Bootstrap scenes built successfully.");
        }

        [MenuItem("AccertOne/Build Complete Lobby (All Steps)")]
        public static void BuildAll()
        {
            EnsureTmpEssentials();
            ConfigureAssetsAndMaterials();
            BuildScenesAndBake();
        }

        private static void ConfigureAllTextures()
        {
            // PBR Maps
            string pbrDir = ArtPath + "/Textures/PBR";
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { pbrDir }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                bool changed = false;
                if (p.Contains("_Normal"))
                {
                    if (imp.textureType != TextureImporterType.NormalMap)
                    {
                        imp.textureType = TextureImporterType.NormalMap;
                        changed = true;
                    }
                }
                else if (p.Contains("_Mask"))
                {
                    if (imp.sRGBTexture)
                    {
                        imp.sRGBTexture = false;
                        changed = true;
                    }
                }
                if (imp.anisoLevel < 8)
                {
                    imp.anisoLevel = 8;
                    changed = true;
                }
                if (changed) imp.SaveAndReimport();
            }

            // Telemetry screens: crisp high quality
            string telDir = ArtPath + "/Textures/Telemetry";
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { telDir }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Default;
                imp.sRGBTexture = true;
                imp.anisoLevel = 8;
                imp.maxTextureSize = 2048;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
            }

            // Sprites: UI, Icons, Modes, Tracks
            string[] spriteDirs = { ArtPath + "/UI", ArtPath + "/Icons", ArtPath + "/Textures/Modes", ArtPath + "/Textures/Tracks" };
            foreach (string dir in spriteDirs)
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { dir }))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                    if (imp == null) continue;
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.mipmapEnabled = false;
                    imp.maxTextureSize = 2048;

                    string fn = Path.GetFileNameWithoutExtension(p);
                    if (fn == "UI_Panel_Chamfer" || fn == "UI_Panel_Outline" || fn == "UI_Button_Primary" ||
                        fn == "UI_Button_Secondary" || fn == "UI_NavTab_Angled" || fn == "UI_Card_Glass" || fn == "UI_Pill")
                    {
                        imp.spriteBorder = new Vector4(26, 26, 26, 26);
                    }
                    imp.SaveAndReimport();
                }
            }
        }

        private static void CreateTmpFonts()
        {
            string[] ttfNames =
            {
                "Roboto-BlackItalic",
                "Roboto-Black",
                "Roboto-Bold",
                "Inter-SemiBold",
                "Inter-Regular",
                "RobotoMono-Regular"
            };

            foreach (string fName in ttfNames)
            {
                string ttfPath = $"{FontPath}/{fName}.ttf";
                string assetPath = $"{FontPath}/{fName}_SDF.asset";
                Font srcFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
                if (srcFont == null)
                {
                    Debug.LogWarning("[AccertOneBuilder] Missing TTF: " + ttfPath);
                    continue;
                }

                TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
                if (existing != null)
                {
                    continue;
                }

                TMP_FontAsset tmpFont = TMP_FontAsset.CreateFontAsset(srcFont);
                tmpFont.name = fName + "_SDF";
                tmpFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                AssetDatabase.CreateAsset(tmpFont, assetPath);

                if (tmpFont.material != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(tmpFont.material)))
                {
                    tmpFont.material.name = fName + "_SDF_Mat";
                    AssetDatabase.AddObjectToAsset(tmpFont.material, tmpFont);
                }
                if (tmpFont.atlasTextures != null)
                {
                    for (int i = 0; i < tmpFont.atlasTextures.Length; i++)
                    {
                        var tex = tmpFont.atlasTextures[i];
                        if (tex != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(tex)))
                        {
                            tex.name = fName + "_SDF_Atlas_" + i;
                            AssetDatabase.AddObjectToAsset(tex, tmpFont);
                        }
                    }
                }
            }
            AssetDatabase.SaveAssets();
        }

        private static Dictionary<string, Material> CreateAllMaterials()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            var mats = new Dictionary<string, Material>();

            Material MakeMat(string name, Color baseCol, float metallic, float smooth, string albedoPath = null, string normalPath = null, string maskPath = null, Color? emission = null, string emitTexPath = null)
            {
                string path = $"{MatPath}/{name}.mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null)
                {
                    m = new Material(urpLit);
                    m.name = name;
                    AssetDatabase.CreateAsset(m, path);
                }
                else
                {
                    m.shader = urpLit;
                }

                m.SetColor("_BaseColor", baseCol);
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_Smoothness", smooth);

                if (!string.IsNullOrEmpty(albedoPath))
                {
                    m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath));
                }
                if (!string.IsNullOrEmpty(normalPath))
                {
                    m.EnableKeyword("_NORMALMAP");
                    m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath));
                    m.SetFloat("_BumpScale", 1.0f);
                }
                if (!string.IsNullOrEmpty(maskPath))
                {
                    m.EnableKeyword("_METALLICSPECGLOSSMAP");
                    m.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(maskPath));
                }

                if (emission.HasValue || !string.IsNullOrEmpty(emitTexPath))
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", emission ?? Color.white);
                    if (!string.IsNullOrEmpty(emitTexPath))
                    {
                        m.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(emitTexPath));
                    }
                }
                else
                {
                    m.DisableKeyword("_EMISSION");
                }

                EditorUtility.SetDirty(m);
                mats[name] = m;
                return m;
            }

            string pbr = ArtPath + "/Textures/PBR";
            string tel = ArtPath + "/Textures/Telemetry";

            MakeMat("Mat_ConcreteFloor", new Color(0.85f, 0.86f, 0.88f), 0.0f, 0.65f,
                $"{pbr}/T_ConcreteFloor_Albedo.png", $"{pbr}/T_ConcreteFloor_Normal.png", $"{pbr}/T_ConcreteFloor_Mask.png");
            MakeMat("Mat_BayPitLift", new Color(0.18f, 0.19f, 0.22f), 0.80f, 0.62f,
                $"{pbr}/T_BrushedSteel_Albedo.png", $"{pbr}/T_BrushedSteel_Normal.png", $"{pbr}/T_BrushedSteel_Mask.png");
            MakeMat("Mat_BayLEDTrim", new Color(0.78f, 0.16f, 0.20f), 0.0f, 0.8f, null, null, null, new Color(0.9f, 0.18f, 0.22f) * 2.4f);

            MakeMat("Mat_CorrugatedWall", new Color(0.78f, 0.80f, 0.84f), 0.35f, 0.45f,
                $"{pbr}/T_CorrugatedWall_Albedo.png", $"{pbr}/T_CorrugatedWall_Normal.png", $"{pbr}/T_CorrugatedWall_Mask.png");
            MakeMat("Mat_WallDado", new Color(0.17f, 0.18f, 0.20f), 0.0f, 0.38f);
            MakeMat("Mat_RedStructuralSteel", new Color(0.68f, 0.11f, 0.15f), 0.55f, 0.62f);
            MakeMat("Mat_GunmetalSteel", new Color(0.22f, 0.24f, 0.27f), 0.82f, 0.64f,
                $"{pbr}/T_BrushedSteel_Albedo.png", $"{pbr}/T_BrushedSteel_Normal.png", $"{pbr}/T_BrushedSteel_Mask.png");
            MakeMat("Mat_WoodCeiling", Color.white, 0.0f, 0.38f,
                $"{pbr}/T_WoodCeiling_Albedo.png", $"{pbr}/T_WoodCeiling_Normal.png");
            MakeMat("Mat_BrushedMetal", new Color(0.85f, 0.87f, 0.90f), 0.90f, 0.72f,
                $"{pbr}/T_BrushedSteel_Albedo.png", $"{pbr}/T_BrushedSteel_Normal.png", $"{pbr}/T_BrushedSteel_Mask.png");
            var carbonMat = MakeMat("Mat_CarbonFiber", Color.white, 0.25f, 0.68f,
                $"{pbr}/T_CarbonWeave_Albedo.png", $"{pbr}/T_CarbonWeave_Normal.png");
            carbonMat.SetTextureScale("_BaseMap", new Vector2(4f, 4f));
            carbonMat.SetTextureScale("_BumpMap", new Vector2(4f, 4f));
            EditorUtility.SetDirty(carbonMat);

            MakeMat("Mat_TireRubber", Color.white, 0.0f, 0.22f,
                $"{pbr}/T_TireRubber_Albedo.png", $"{pbr}/T_TireRubber_Normal.png");
            MakeMat("Mat_WheelRim", new Color(0.32f, 0.34f, 0.38f), 0.90f, 0.74f);
            MakeMat("Mat_TireRingRed", new Color(0.78f, 0.15f, 0.19f), 0.10f, 0.55f);
            MakeMat("Mat_TireRingYellow", new Color(0.86f, 0.66f, 0.12f), 0.10f, 0.55f);
            MakeMat("Mat_TireRingWhite", new Color(0.88f, 0.88f, 0.86f), 0.10f, 0.55f);

            MakeMat("Mat_CabinetBody", new Color(0.16f, 0.17f, 0.20f), 0.65f, 0.66f);
            MakeMat("Mat_CabinetRedAccent", new Color(0.72f, 0.12f, 0.16f), 0.50f, 0.68f);
            MakeMat("Mat_WorkbenchTop", new Color(0.42f, 0.29f, 0.17f), 0.0f, 0.45f,
                $"{pbr}/T_WoodCeiling_Albedo.png", $"{pbr}/T_WoodCeiling_Normal.png");
            MakeMat("Mat_FrostedGlass", new Color(0.72f, 0.78f, 0.86f), 0.1f, 0.82f, null, null, null, new Color(0.50f, 0.56f, 0.64f) * 0.45f);
            MakeMat("Mat_LightDiffuserEmissive", Color.white, 0.0f, 0.9f, null, null, null, new Color(1.0f, 0.97f, 0.92f) * 2.8f);

            MakeMat("Mat_Screen_Main", Color.white, 0.0f, 0.82f, $"{tel}/T_Telemetry_Main.png", null, null, Color.white * 1.15f, $"{tel}/T_Telemetry_Main.png");
            MakeMat("Mat_Screen_BayStatus", Color.white, 0.0f, 0.82f, $"{tel}/T_Telemetry_BayStatus.png", null, null, Color.white * 1.15f, $"{tel}/T_Telemetry_BayStatus.png");
            MakeMat("Mat_Screen_Circuit", Color.white, 0.0f, 0.82f, $"{tel}/T_Telemetry_Circuit.png", null, null, Color.white * 1.15f, $"{tel}/T_Telemetry_Circuit.png");
            MakeMat("Mat_WallBranding", Color.white, 0.25f, 0.65f, $"{tel}/T_WallBranding_AccertOne.png", null, null, Color.white * 0.75f, $"{tel}/T_WallBranding_AccertOne.png");

            AssetDatabase.SaveAssets();
            return mats;
        }

        private static void ConfigureFbxImporters(Dictionary<string, Material> mats)
        {
            string[] fbxFiles =
            {
                "Garage_Architecture.fbx",
                "Garage_LightingRig.fbx",
                "Garage_OverheadMonitors.fbx",
                "Garage_TireRacks.fbx",
                "Garage_WorkshopEquipment.fbx"
            };

            foreach (string fbx in fbxFiles)
            {
                string path = $"{EnvPath}/{fbx}";
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null)
                {
                    Debug.LogWarning("[AccertOneBuilder] FBX not found: " + path);
                    continue;
                }

                imp.generateSecondaryUV = true;
                imp.importBlendShapes = false;
                imp.importAnimation = false;
                imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;

                foreach (var kv in mats)
                {
                    imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
                }

                imp.SaveAndReimport();
            }
        }

        private static void ConfigureUrpAndPostProcess()
        {
            // Ensure GPUResidentDrawer doesn't emit BatchDrawCommand errors on scene unload in Unity 6 URP
            var pcRp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
            if (pcRp != null)
            {
                var soRp = new SerializedObject(pcRp);
                var grd = soRp.FindProperty("m_GPUResidentDrawerMode");
                if (grd != null && grd.intValue != 0)
                {
                    grd.intValue = 0;
                    soRp.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(pcRp);
                }
            }

            // Create clean LobbyVolumeProfile
            string volPath = $"{SettingsPath}/LobbyVolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(volPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, volPath);
            }

            if (!profile.TryGet(out Tonemapping tone)) tone = profile.Add<Tonemapping>(true);
            tone.active = true;
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;

            if (!profile.TryGet(out Bloom bloom)) bloom = profile.Add<Bloom>(true);
            bloom.active = true;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.12f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.28f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.62f;

            if (!profile.TryGet(out Vignette vig)) vig = profile.Add<Vignette>(true);
            vig.active = true;
            vig.intensity.overrideState = true;
            vig.intensity.value = 0.22f;
            vig.smoothness.overrideState = true;
            vig.smoothness.value = 0.45f;

            if (!profile.TryGet(out ColorAdjustments ca)) ca = profile.Add<ColorAdjustments>(true);
            ca.active = true;
            ca.postExposure.overrideState = true;
            ca.postExposure.value = 0.05f;
            ca.contrast.overrideState = true;
            ca.contrast.value = 8f;

            if (!profile.TryGet(out DepthOfField dof)) dof = profile.Add<DepthOfField>(false);
            dof.active = false;
            dof.mode.overrideState = true;
            dof.mode.value = DepthOfFieldMode.Bokeh;

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
        }

        private class UiAssetBundle
        {
            public TMP_FontAsset fontDisplayItalic, fontDisplayBlack, fontHeadingBold, fontBodySemiBold, fontBodyRegular, fontMono;
            public Sprite panelChamfer, panelOutline, btnPrimary, btnSecondary, navTab, cardGlass, pill, gradBottom, gradSide, logoMark;
            public List<AccertUIAssets.NamedSprite> named = new List<AccertUIAssets.NamedSprite>();
        }

        private static UiAssetBundle CollectUiAssetsData()
        {
            var b = new UiAssetBundle
            {
                fontDisplayItalic = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/Roboto-BlackItalic_SDF.asset"),
                fontDisplayBlack = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/Roboto-Black_SDF.asset"),
                fontHeadingBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/Roboto-Bold_SDF.asset"),
                fontBodySemiBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/Inter-SemiBold_SDF.asset"),
                fontBodyRegular = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/Inter-Regular_SDF.asset"),
                fontMono = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontPath}/RobotoMono-Regular_SDF.asset"),

                panelChamfer = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Panel_Chamfer.png"),
                panelOutline = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Panel_Outline.png"),
                btnPrimary = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Button_Primary.png"),
                btnSecondary = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Button_Secondary.png"),
                navTab = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_NavTab_Angled.png"),
                cardGlass = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Card_Glass.png"),
                pill = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Pill.png"),
                gradBottom = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Gradient_Bottom.png"),
                gradSide = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Gradient_Side.png"),
                logoMark = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/UI/UI_Logo_AccertOne.png"),
            };

            string[] dirs = { ArtPath + "/Icons", ArtPath + "/Textures/Modes", ArtPath + "/Textures/Tracks" };
            foreach (string dir in dirs)
            {
                foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { dir }))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                    if (sp != null)
                    {
                        b.named.Add(new AccertUIAssets.NamedSprite
                        {
                            key = Path.GetFileNameWithoutExtension(p),
                            sprite = sp
                        });
                    }
                }
            }
            return b;
        }

        private static void BuildMainLobbyScene(UiAssetBundle uiData)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.26f, 0.30f);
            RenderSettings.ambientEquatorColor = new Color(0.16f, 0.17f, 0.20f);
            RenderSettings.ambientGroundColor = new Color(0.08f, 0.08f, 0.09f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.07f, 0.08f, 0.09f);
            RenderSettings.fogDensity = 0.008f;

            // 1. 3D Garage Environment
            var envRoot = new GameObject("Environment_Garage");
            string[] fbxs =
            {
                "Garage_Architecture.fbx",
                "Garage_LightingRig.fbx",
                "Garage_OverheadMonitors.fbx",
                "Garage_TireRacks.fbx",
                "Garage_WorkshopEquipment.fbx"
            };
            Renderer pitLedRenderer = null;
            foreach (string f in fbxs)
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvPath}/{f}");
                if (asset == null) continue;
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                inst.transform.SetParent(envRoot.transform, false);
                inst.transform.localPosition = Vector3.zero;
                // Rotate 180 deg around Y so Blender +Y (back doors/monitors) faces Unity +Z (forward in front of camera)
                // and Blender -X (left tire racks / clerestory windows) aligns with Unity -X (left side of view).
                inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ReflectionProbeStatic | StaticEditorFlags.ContributeGI);
                    if (r.gameObject.name.Contains("Pit_LED_N"))
                    {
                        pitLedRenderer = r;
                    }
                }
            }

            // 2. Lighting Rig & Box-Projected Reflection Probe
            var lightRoot = new GameObject("Lighting");
            CreateDirectionalLight("Clerestory_SunKey", lightRoot.transform, new Vector3(36f, 42f, 0f), new Color(1.0f, 0.94f, 0.86f), 1.75f, LightShadows.Soft);
            for (int i = -1; i <= 1; i++)
            {
                CreateSpotLight($"BaySoftbox_{i + 1}", lightRoot.transform, new Vector3(i * 1.55f, 4.52f, 0f), new Vector3(90f, 0f, 0f), new Color(1.0f, 0.97f, 0.93f), 26f, 12f, 112f);
            }
            CreatePointLight("Workshop_Fill_Left", lightRoot.transform, new Vector3(-5.8f, 3.6f, 2.5f), new Color(0.85f, 0.90f, 0.98f), 10f, 14f);
            CreatePointLight("Workshop_Fill_Right", lightRoot.transform, new Vector3(5.8f, 3.6f, 2.5f), new Color(0.98f, 0.92f, 0.85f), 10f, 14f);
            CreatePointLight("Rear_BayFill", lightRoot.transform, new Vector3(0f, 3.8f, 7.2f), new Color(0.92f, 0.93f, 0.96f), 8.5f, 14f);
            CreatePointLight("Ceiling_WarmBounce", lightRoot.transform, new Vector3(0f, 4.35f, 1.8f), new Color(1.0f, 0.84f, 0.66f), 6.0f, 14f);
            CreatePointLight("Rear_RedAccent_L", lightRoot.transform, new Vector3(-4.2f, 4.4f, 7.8f), new Color(0.78f, 0.16f, 0.20f), 2.2f, 9f);
            CreatePointLight("Rear_RedAccent_R", lightRoot.transform, new Vector3(4.2f, 4.4f, 7.8f), new Color(0.78f, 0.16f, 0.20f), 2.2f, 9f);

            var probeGo = new GameObject("Garage_ReflectionProbe");
            probeGo.transform.SetParent(lightRoot.transform, false);
            probeGo.transform.position = new Vector3(0f, 2.6f, 0.8f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.resolution = 512;
            probe.boxProjection = true;
            probe.size = new Vector3(18.5f, 6.6f, 20.5f);
            probe.intensity = 1.15f;

            // 3. Post-Process Global Volume
            var volGo = new GameObject("PostProcess_GlobalVolume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>($"{SettingsPath}/LobbyVolumeProfile.asset");

            // 4. Empty Car Presentation Anchor (0,0,0) - NO car mounted!
            var carAnchor = new GameObject("CarPresentationAnchor");
            carAnchor.transform.position = Vector3.zero;
            var carCtrl = carAnchor.AddComponent<CarPresentationController>();
            var soCar = new SerializedObject(carCtrl);
            soCar.FindProperty("bayLedTrimRenderer").objectReferenceValue = pitLedRenderer;
            soCar.ApplyModifiedPropertiesWithoutUndo();

            // 5. Camera Rig + Main Camera
            var camRig = new GameObject("LobbyCameraRig");
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(camRig.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = AccertTheme.ObsidianBg;
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.15f;
            cam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
            var urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            urpCam.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            urpCam.antialiasingQuality = AntialiasingQuality.High;

            var camCtrl = camRig.AddComponent<LobbyCameraController>();
            var soCam = new SerializedObject(camCtrl);
            soCam.FindProperty("targetCamera").objectReferenceValue = cam;
            soCam.FindProperty("lookPivot").objectReferenceValue = carAnchor.transform;
            soCam.ApplyModifiedPropertiesWithoutUndo();
            camCtrl.ApplyModeInstant(LobbyCameraMode.Home);

            // 6. Audio Root
            var audioGo = new GameObject("AudioRoot");
            var audioMgr = audioGo.AddComponent<AudioManager>();
            audioMgr.ConfigureClips(
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/Ambience/Garage_Ambience_Loop.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_Hover.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_Select.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_TabSwitch.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_Back.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_Confirm.wav"),
                AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioPath}/UI/UI_Error.wav"));

            // 7. Lobby Root + Managers
            var lobbyRoot = new GameObject("LobbyRoot");
            var navMgr = lobbyRoot.AddComponent<NavigationManager>();
            var ppCtrl = lobbyRoot.AddComponent<LobbyPostProcessController>();
            var soPp = new SerializedObject(ppCtrl);
            soPp.FindProperty("globalVolume").objectReferenceValue = vol;
            soPp.ApplyModifiedPropertiesWithoutUndo();
            var lobbyMgr = lobbyRoot.AddComponent<LobbyManager>();
            var soLobby = new SerializedObject(lobbyMgr);
            soLobby.FindProperty("cameraController").objectReferenceValue = camCtrl;
            soLobby.FindProperty("postProcessController").objectReferenceValue = ppCtrl;
            soLobby.FindProperty("navigationManager").objectReferenceValue = navMgr;
            soLobby.ApplyModifiedPropertiesWithoutUndo();

            // 8. Canvas + UI Assets + All 12 Screen Views
            var canvasGo = new GameObject("LobbyCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var uiAssets = canvasGo.AddComponent<AccertUIAssets>();
            uiAssets.fontDisplayItalic = uiData.fontDisplayItalic;
            uiAssets.fontDisplayBlack = uiData.fontDisplayBlack;
            uiAssets.fontHeadingBold = uiData.fontHeadingBold;
            uiAssets.fontBodySemiBold = uiData.fontBodySemiBold;
            uiAssets.fontBodyRegular = uiData.fontBodyRegular;
            uiAssets.fontMono = uiData.fontMono;
            uiAssets.panelChamfer = uiData.panelChamfer;
            uiAssets.panelOutline = uiData.panelOutline;
            uiAssets.buttonPrimary = uiData.btnPrimary;
            uiAssets.buttonSecondary = uiData.btnSecondary;
            uiAssets.navTabAngled = uiData.navTab;
            uiAssets.cardGlass = uiData.cardGlass;
            uiAssets.pill = uiData.pill;
            uiAssets.gradientBottom = uiData.gradBottom;
            uiAssets.gradientSide = uiData.gradSide;
            uiAssets.logoMark = uiData.logoMark;
            uiAssets.namedSprites = uiData.named;
            uiAssets.BuildLookup();

            // Screen Containers
            BuildScreen<HomeScreenView>(canvasGo.transform, "View_Home", v => v.BuildUI(uiAssets));
            BuildScreen<GarageScreenView>(canvasGo.transform, "View_Garage", v => v.BuildUI(uiAssets));
            BuildScreen<PlayModeScreenView>(canvasGo.transform, "View_PlayModes", v => v.BuildUI(uiAssets));
            BuildScreen<MultiplayerEntryView>(canvasGo.transform, "View_MultiplayerEntry", v => v.BuildUI(uiAssets));
            BuildScreen<MultiplayerBrowserView>(canvasGo.transform, "View_MultiplayerBrowser", v => v.BuildUI(uiAssets));
            BuildScreen<MultiplayerCreateView>(canvasGo.transform, "View_MultiplayerCreate", v => v.BuildUI(uiAssets));
            BuildScreen<MultiplayerRoomView>(canvasGo.transform, "View_MultiplayerRoom", v => v.BuildUI(uiAssets));
            BuildScreen<CareerScreenView>(canvasGo.transform, "View_Career", v => v.BuildUI(uiAssets));
            BuildScreen<EventsScreenView>(canvasGo.transform, "View_Events", v => v.BuildUI(uiAssets));
            BuildScreen<SpecialDealsScreenView>(canvasGo.transform, "View_SpecialDeals", v => v.BuildUI(uiAssets));
            BuildScreen<ProfileScreenView>(canvasGo.transform, "View_Profile", v => v.BuildUI(uiAssets));
            BuildScreen<SettingsScreenView>(canvasGo.transform, "View_Settings", v => v.BuildUI(uiAssets));

            // Global Navigation Bar (on top of Home)
            var navGo = new GameObject("View_NavigationChrome", typeof(RectTransform));
            navGo.transform.SetParent(canvasGo.transform, false);
            var nrt = navGo.GetComponent<RectTransform>();
            nrt.anchorMin = Vector2.zero;
            nrt.anchorMax = Vector2.one;
            nrt.offsetMin = Vector2.zero;
            nrt.offsetMax = Vector2.zero;
            var navView = navGo.AddComponent<NavigationBarView>();
            navView.BuildUI(uiAssets);

            // 9. EventSystem with InputSystemUIInputModule
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            EditorSceneManager.SaveScene(scene, ScenesPath + "/MainLobby.unity");

            // Bake Reflection Probe cleanly to asset
            string probeAssetPath = ScenesPath + "/MainLobby/Garage_ReflectionProbe.exr";
            Directory.CreateDirectory(ScenesPath + "/MainLobby");
            Lightmapping.BakeReflectionProbe(probe, probeAssetPath);
            EditorSceneManager.SaveScene(scene, ScenesPath + "/MainLobby.unity");
        }

        private static void BuildScreen<T>(Transform parent, string name, Action<T> buildFn) where T : BaseScreenView
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var comp = go.AddComponent<T>();
            buildFn(comp);
        }

        private static void BuildBootstrapScene(UiAssetBundle uiData)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = AccertTheme.ObsidianBg;
            camGo.AddComponent<UniversalAdditionalCameraData>();

            var canvasGo = new GameObject("BootstrapCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var bg = AccertUIFactory.StretchFull("ObsidianBg", canvasGo.transform);
            AccertUIFactory.AddImage(bg, null, AccertTheme.ObsidianBg);

            var titleRt = AccertUIFactory.CreateRect("Title", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320, 10), new Vector2(320, 80));
            AccertUIFactory.AddText("T", titleRt, "// ACCERT ONE", uiData.fontDisplayItalic, 46f, AccertTheme.TextPrimary, TextAlignmentOptions.Center);

            var statusRt = AccertUIFactory.CreateRect("Status", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320, -40), new Vector2(320, -6));
            var statusTxt = AccertUIFactory.AddText("S", statusRt, "INITIALIZING WORKS HEADQUARTERS...", uiData.fontMono, 13f, AccertTheme.TextSecondary, TextAlignmentOptions.Center);

            var barRt = AccertUIFactory.CreateRect("ProgressBar", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-220, -68), new Vector2(220, -58));
            AccertUIFactory.AddImage(barRt, null, AccertTheme.Gunmetal);
            var fillArea = AccertUIFactory.StretchFull("FillArea", barRt);
            var fillRt = AccertUIFactory.StretchFull("Fill", fillArea);
            AccertUIFactory.AddImage(fillRt, null, AccertTheme.RacingRed);
            var sld = barRt.gameObject.AddComponent<Slider>();
            sld.fillRect = fillRt;
            sld.interactable = false;

            var bootGo = new GameObject("GameBootstrap");
            var boot = bootGo.AddComponent<GameBootstrap>();
            var soBoot = new SerializedObject(boot);
            soBoot.FindProperty("progressBar").objectReferenceValue = sld;
            soBoot.FindProperty("statusLabel").objectReferenceValue = statusTxt;
            soBoot.FindProperty("autoLoadMainLobby").boolValue = true;
            soBoot.ApplyModifiedPropertiesWithoutUndo();

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            EditorSceneManager.SaveScene(scene, ScenesPath + "/Bootstrap.unity");
        }

        private static void UpdateBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenesPath + "/Bootstrap.unity", true),
                new EditorBuildSettingsScene(ScenesPath + "/MainLobby.unity", true)
            };
        }

        private static void CreateDirectionalLight(string name, Transform parent, Vector3 rot, Color col, float intensity, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.rotation = Quaternion.Euler(rot);
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = col;
            l.intensity = intensity;
            l.shadows = shadows;
            l.shadowStrength = 0.72f;
        }

        private static void CreateSpotLight(string name, Transform parent, Vector3 pos, Vector3 rot, Color col, float intensity, float range, float angle)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(rot);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = col;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.55f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.65f;
        }

        private static void CreatePointLight(string name, Transform parent, Vector3 pos, Color col, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = col;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
        }
    }
}
