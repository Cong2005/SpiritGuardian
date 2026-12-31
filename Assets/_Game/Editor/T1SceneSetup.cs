using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game01.Editor
{
    public static class T1SceneSetup
    {
        private const string BaseFolder = "Assets/_Game";
        private const string ScriptsFolder = BaseFolder + "/Scripts";
        private const string PrefabsFolder = BaseFolder + "/Prefabs";
        private const string SpritesFolder = BaseFolder + "/Sprites";
        private const string DataFolder = BaseFolder + "/Data";
        private const string ScenesFolder = BaseFolder + "/Scenes";
        private const string AudioFolder = BaseFolder + "/Audio";

        private const string PlaceholderSpritePath = SpritesFolder + "/player_placeholder.png";
        private const string PixelLabSpritePath = SpritesFolder + "/hero_pixellab_test.png";
        private const string GroundTexturePath = SpritesFolder + "/ground_checker.png";
        private const string GroundMatPath = SpritesFolder + "/Ground_Mat.mat";
        private const string BlockMatPath = SpritesFolder + "/Block_Mat.mat";
        private const string PlayerPrefabPath = PrefabsFolder + "/Player.prefab";
        private const string MainScenePath = ScenesFolder + "/Main.unity";
        private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

        [MenuItem("Game01/Setup T1 Scene")]
        public static void SetupT1Scene()
        {
            EnsureFolders();

            CreatePlaceholderSprite();
            CreateGroundTexture();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            ConfigureSpriteImporter(PlaceholderSpritePath, 32f);
            if (File.Exists(PixelLabSpritePath))
            {
                ConfigureSpriteImporter(PixelLabSpritePath, 32f);
            }
            ConfigureTextureImporter(GroundTexturePath);

            Sprite placeholderSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderSpritePath);
            Texture2D groundTex = AssetDatabase.LoadAssetAtPath<Texture2D>(GroundTexturePath);

            Material groundMat = CreateOrUpdateMaterial(GroundMatPath, groundTex, Color.white, new Vector2(12f, 12f));
            Material blockMat = CreateOrUpdateMaterial(BlockMatPath, null, new Color(0.42f, 0.48f, 0.56f), Vector2.one);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Light
            Light mainLight = Object.FindFirstObjectByType<Light>();
            if (mainLight != null)
            {
                mainLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                mainLight.intensity = 1.2f;
            }

            // Ground plane (24x24 units)
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(2.4f, 1f, 2.4f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMat;

            // Simple 3D reference cubes for depth perception
            Vector3[] cubePositions =
            {
                new Vector3(-7f, 0.75f, 6f),
                new Vector3(7f, 0.75f, 6f),
                new Vector3(-7f, 0.75f, -5f),
                new Vector3(7f, 0.75f, -5f)
            };
            for (int i = 0; i < cubePositions.Length; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"ReferenceBlock_{i + 1}";
                cube.transform.position = cubePositions[i];
                cube.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                cube.GetComponent<Renderer>().sharedMaterial = blockMat;
            }

            // Player object
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;

            CharacterController cc = player.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.height = 1.8f;
            cc.radius = 0.4f;
            cc.skinWidth = 0.04f;

            // Child 2D sprite facing camera
            GameObject spriteChild = new GameObject("Sprite");
            spriteChild.transform.SetParent(player.transform, false);
            spriteChild.transform.localPosition = Vector3.zero;

            SpriteRenderer sr = spriteChild.AddComponent<SpriteRenderer>();
            sr.sprite = placeholderSprite;
            sr.sortingOrder = 1;
            sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            spriteChild.AddComponent<BillboardToCamera>();

            PlayerMovement movement = player.AddComponent<PlayerMovement>();
            SerializedObject moveSO = new SerializedObject(movement);
            moveSO.FindProperty("moveSpeed").floatValue = 5f;
            moveSO.FindProperty("spriteRenderer").objectReferenceValue = sr;
            moveSO.FindProperty("spriteFacesRight").boolValue = true;

            InputActionReference moveActionRef = FindMoveActionReference();
            if (moveActionRef != null)
            {
                moveSO.FindProperty("moveActionReference").objectReferenceValue = moveActionRef;
            }
            moveSO.ApplyModifiedPropertiesWithoutUndo();

            // Save prefab
            PrefabUtility.SaveAsPrefabAssetAndConnect(player, PlayerPrefabPath, InteractionMode.AutomatedAction);

            // Camera setup: 45-degree tilted, follows player, no rotation
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.transform.position = new Vector3(0f, 9f, -9f);
                mainCam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = new Color(0.18f, 0.22f, 0.28f);

                if (mainCam.GetComponent<UniversalAdditionalCameraData>() == null)
                {
                    mainCam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                }

                CameraFollow camFollow = mainCam.gameObject.AddComponent<CameraFollow>();
                SerializedObject camSO = new SerializedObject(camFollow);
                camSO.FindProperty("target").objectReferenceValue = player.transform;
                camSO.FindProperty("offset").vector3Value = new Vector3(0f, 9f, -9f);
                camSO.FindProperty("pitchDegrees").floatValue = 45f;
                camSO.FindProperty("smoothTime").floatValue = 0.12f;
                camSO.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.SaveScene(scene, MainScenePath);
            SetBuildScene(MainScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log("[T1SceneSetup] Created Main scene, Player prefab, placeholder sprite, and ground texture successfully.");
        }

        private static void EnsureFolders()
        {
            string[] folders = { ScriptsFolder, PrefabsFolder, SpritesFolder, DataFolder, ScenesFolder, AudioFolder };
            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
                    string leaf = Path.GetFileName(folder);
                    if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(leaf))
                    {
                        AssetDatabase.CreateFolder(parent, leaf);
                    }
                }
            }
        }

        private static InputActionReference FindMoveActionReference()
        {
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath);
            foreach (Object asset in subAssets)
            {
                if (asset is InputActionReference actionRef && actionRef.name == "Player/Move")
                {
                    return actionRef;
                }
            }
            return null;
        }

        private static void CreatePlaceholderSprite()
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color clear = new Color(0f, 0f, 0f, 0f);
            Color outline = new Color(0.08f, 0.08f, 0.12f, 1f);
            Color skin = new Color(0.98f, 0.80f, 0.64f, 1f);
            Color hair = new Color(0.28f, 0.25f, 0.29f, 1f);
            Color jacket = new Color(0.20f, 0.55f, 0.90f, 1f);
            Color jacketShade = new Color(0.13f, 0.36f, 0.66f, 1f);
            Color boots = new Color(0.25f, 0.22f, 0.20f, 1f);
            Color eye = new Color(0.10f, 0.12f, 0.18f, 1f);
            Color eyeWhite = Color.white;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, clear);
                }
            }

            // Fill chibi silhouette (big head, small body, facing right)
            FillRect(tex, 20, 4, 10, 8, boots);      // left boot
            FillRect(tex, 34, 4, 10, 8, boots);      // right boot
            FillRect(tex, 18, 12, 28, 16, jacket);   // torso
            FillRect(tex, 18, 12, 8, 16, jacketShade); // side shade
            FillRect(tex, 14, 14, 6, 12, jacketShade); // back arm
            FillRect(tex, 44, 14, 6, 12, jacket);    // front arm
            FillRect(tex, 16, 28, 32, 28, skin);     // big head
            FillRect(tex, 14, 40, 36, 18, hair);     // hair top
            FillRect(tex, 14, 30, 8, 14, hair);      // hair back
            FillRect(tex, 22, 36, 8, 4, hair);       // bang left
            FillRect(tex, 38, 36, 10, 4, hair);      // bang right

            // Eyes slightly shifted right to clearly show facing direction
            FillRect(tex, 29, 34, 5, 6, eyeWhite);
            FillRect(tex, 31, 34, 3, 5, eye);
            FillRect(tex, 40, 34, 5, 6, eyeWhite);
            FillRect(tex, 42, 34, 3, 5, eye);

            // Add 1-pixel dark outline around opaque pixels
            Color[] src = tex.GetPixels();
            Color[] dst = (Color[])src.Clone();
            for (int y = 1; y < size - 1; y++)
            {
                for (int x = 1; x < size - 1; x++)
                {
                    int idx = y * size + x;
                    if (src[idx].a > 0f) continue;

                    if (src[idx - 1].a > 0f || src[idx + 1].a > 0f ||
                        src[idx - size].a > 0f || src[idx + size].a > 0f)
                    {
                        dst[idx] = outline;
                    }
                }
            }
            tex.SetPixels(dst);
            tex.Apply();

            File.WriteAllBytes(PlaceholderSpritePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void CreateGroundTexture()
        {
            const int size = 32;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color light = new Color(0.50f, 0.56f, 0.44f, 1f);
            Color dark = new Color(0.44f, 0.50f, 0.38f, 1f);
            Color grid = new Color(0.39f, 0.45f, 0.34f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool alt = ((x / 16) + (y / 16)) % 2 == 0;
                    Color c = alt ? light : dark;
                    if (x % 16 == 0 || y % 16 == 0)
                    {
                        c = grid;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            File.WriteAllBytes(GroundTexturePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color color)
        {
            for (int y = y0; y < y0 + h; y++)
            {
                for (int x = x0; x < x0 + w; x++)
                {
                    if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                    {
                        tex.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void ConfigureSpriteImporter(string path, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
        }

        private static void ConfigureTextureImporter(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }

        private static Material CreateOrUpdateMaterial(string path, Texture2D mainTex, Color color, Vector2 tiling)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (urpLit != null)
            {
                mat.shader = urpLit;
            }

            if (mainTex != null)
            {
                mat.SetTexture("_BaseMap", mainTex);
                mat.SetTextureScale("_BaseMap", tiling);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", 0.05f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void SetBuildScene(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(scenePath, true)
            };

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path != scenePath)
                {
                    scenes.Add(existing);
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
