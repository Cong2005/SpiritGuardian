using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game01.Editor
{
    public static class T2SceneSetup
    {
        private const string MainScenePath = "Assets/_Game/Scenes/Main.unity";
        private const string PlayerPrefabPath = "Assets/_Game/Prefabs/Player.prefab";
        private const string PunchingBagPrefabPath = "Assets/_Game/Prefabs/PunchingBag.prefab";
        private const string PunchingBagMatPath = "Assets/_Game/Sprites/PunchingBag_Mat.mat";
        private const string AttackIndicatorMatPath = "Assets/_Game/Sprites/AttackIndicator_Mat.mat";

        [MenuItem("Game01/Setup T2 Scene")]
        public static void SetupT2Scene()
        {
            Material bagMat = CreateOrUpdateMaterial(PunchingBagMatPath, new Color(0.76f, 0.54f, 0.34f, 1f), "Universal Render Pipeline/Lit", false);
            Material indicatorMat = CreateOrUpdateMaterial(AttackIndicatorMatPath, new Color(1f, 0.9f, 0.3f, 0.45f), "Universal Render Pipeline/Unlit", true);

            UpdatePlayerPrefab(indicatorMat);
            GameObject bagPrefab = CreateOrUpdatePunchingBagPrefab(bagMat);

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != MainScenePath)
            {
                activeScene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            }

            // Remove existing PunchingBag instances so re-running stays clean
            GameObject existingBag = GameObject.Find("PunchingBag");
            while (existingBag != null)
            {
                Object.DestroyImmediate(existingBag);
                existingBag = GameObject.Find("PunchingBag");
            }

            GameObject bagInstance = (GameObject)PrefabUtility.InstantiatePrefab(bagPrefab, activeScene);
            bagInstance.name = "PunchingBag";
            bagInstance.transform.position = new Vector3(3.5f, 0.9f, 0f);

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            AssetDatabase.SaveAssets();

            Debug.Log("[T2SceneSetup] Đã thêm PlayerAttack (phím J, sát thương 10) vào Player.prefab và đặt PunchingBag (50 máu) vào Main.unity.");
        }

        private static void UpdatePlayerPrefab(Material indicatorMat)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                Transform indicator = root.transform.Find("AttackIndicator");
                if (indicator == null)
                {
                    GameObject indObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    indObj.name = "AttackIndicator";
                    Collider col = indObj.GetComponent<Collider>();
                    if (col != null)
                    {
                        Object.DestroyImmediate(col);
                    }
                    indObj.transform.SetParent(root.transform, false);
                    indObj.transform.localPosition = new Vector3(1.15f, 0.9f, 0f);
                    indObj.transform.localScale = Vector3.one * 1.4f;
                    indObj.SetActive(false);
                    indicator = indObj.transform;
                }

                Renderer indRenderer = indicator.GetComponent<Renderer>();
                if (indRenderer != null)
                {
                    indRenderer.sharedMaterial = indicatorMat;
                    indRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    indRenderer.receiveShadows = false;
                }

                PlayerAttack attack = root.GetComponent<PlayerAttack>();
                if (attack == null)
                {
                    attack = root.AddComponent<PlayerAttack>();
                }

                SerializedObject so = new SerializedObject(attack);
                so.FindProperty("attackDamage").floatValue = 10f;
                so.FindProperty("attackRadius").floatValue = 1.0f;
                so.FindProperty("attackOffsetDistance").floatValue = 1.15f;
                so.FindProperty("attackCooldown").floatValue = 0.3f;
                so.FindProperty("attackIndicator").objectReferenceValue = indicator;
                so.FindProperty("indicatorDuration").floatValue = 0.12f;
                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject CreateOrUpdatePunchingBagPrefab(Material bagMat)
        {
            GameObject bag = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bag.name = "PunchingBag";
            bag.transform.position = Vector3.zero;
            bag.transform.localScale = new Vector3(1f, 0.9f, 1f);

            Renderer r = bag.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = bagMat;
            }

            Health health = bag.AddComponent<Health>();
            SerializedObject healthSO = new SerializedObject(health);
            healthSO.FindProperty("maxHealth").floatValue = 50f;
            healthSO.FindProperty("destroyOnDeath").boolValue = true;
            healthSO.ApplyModifiedPropertiesWithoutUndo();

            HitFlash flash = bag.AddComponent<HitFlash>();
            SerializedObject flashSO = new SerializedObject(flash);
            flashSO.FindProperty("targetRenderer").objectReferenceValue = r;
            flashSO.FindProperty("flashColor").colorValue = new Color(1f, 0.35f, 0.25f, 1f);
            flashSO.FindProperty("flashDuration").floatValue = 0.1f;
            flashSO.FindProperty("punchScale").floatValue = 1.12f;
            flashSO.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(bag, PunchingBagPrefabPath);
            Object.DestroyImmediate(bag);
            return savedPrefab;
        }

        private static Material CreateOrUpdateMaterial(string path, Color color, string shaderName, bool transparent)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find(shaderName) ?? Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (shader != null)
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", color);
            if (!transparent)
            {
                mat.SetFloat("_Smoothness", 0.1f);
            }
            else
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
