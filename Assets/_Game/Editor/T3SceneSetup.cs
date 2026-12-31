using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game01.Editor
{
    public static class T3SceneSetup
    {
        private const string MainScenePath = "Assets/_Game/Scenes/Main.unity";
        private const string PlayerPrefabPath = "Assets/_Game/Prefabs/Player.prefab";
        private const string CanvasName = "PlayerHealthCanvas";

        [MenuItem("Game01/Setup T3 Scene")]
        public static void SetupT3Scene()
        {
            UpdatePlayerPrefab();

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != MainScenePath)
            {
                activeScene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            }

            GameObject player = GameObject.Find("Player");
            Health playerHealth = player != null ? player.GetComponent<Health>() : null;
            if (playerHealth == null)
            {
                Debug.LogError("[T3SceneSetup] Không tìm thấy Player hoặc component Health trong Main.unity!");
                return;
            }

            CreateOrReplaceHealthBarCanvas(playerHealth);

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            AssetDatabase.SaveAssets();

            Debug.Log("[T3SceneSetup] Đã thêm Health (100 máu), PlayerDodge (Space, hồi 1s) vào Player.prefab và tạo thanh máu người chơi trong Main.unity.");
        }

        private static void UpdatePlayerPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                Health health = root.GetComponent<Health>();
                if (health == null)
                {
                    health = root.AddComponent<Health>();
                }

                SerializedObject healthSO = new SerializedObject(health);
                healthSO.FindProperty("maxHealth").floatValue = 100f;
                healthSO.FindProperty("destroyOnDeath").boolValue = false;
                healthSO.ApplyModifiedPropertiesWithoutUndo();

                PlayerDodge dodge = root.GetComponent<PlayerDodge>();
                if (dodge == null)
                {
                    dodge = root.AddComponent<PlayerDodge>();
                }

                SpriteRenderer sr = root.GetComponentInChildren<SpriteRenderer>();
                SerializedObject dodgeSO = new SerializedObject(dodge);
                dodgeSO.FindProperty("dodgeSpeed").floatValue = 14f;
                dodgeSO.FindProperty("dodgeDuration").floatValue = 0.18f;
                dodgeSO.FindProperty("dodgeCooldown").floatValue = 1f;
                dodgeSO.FindProperty("invulnerableDuringDodge").boolValue = true;
                dodgeSO.FindProperty("spriteRenderer").objectReferenceValue = sr;
                dodgeSO.FindProperty("dodgeAlpha").floatValue = 0.55f;
                dodgeSO.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void CreateOrReplaceHealthBarCanvas(Health playerHealth)
        {
            GameObject existing = GameObject.Find(CanvasName);
            while (existing != null)
            {
                Object.DestroyImmediate(existing);
                existing = GameObject.Find(CanvasName);
            }

            // Canvas
            GameObject canvasObj = new GameObject(CanvasName);
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            // Container (top-left)
            GameObject containerObj = new GameObject("HealthBarContainer", typeof(RectTransform), typeof(Image));
            containerObj.transform.SetParent(canvasObj.transform, false);
            RectTransform containerRect = containerObj.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0f, 1f);
            containerRect.anchorMax = new Vector2(0f, 1f);
            containerRect.pivot = new Vector2(0f, 1f);
            containerRect.anchoredPosition = new Vector2(24f, -24f);
            containerRect.sizeDelta = new Vector2(240f, 28f);

            Image bgImage = containerObj.GetComponent<Image>();
            bgImage.color = new Color(0.10f, 0.12f, 0.16f, 0.90f);
            bgImage.raycastTarget = false;

            // Fill area with 4px padding
            GameObject fillAreaObj = new GameObject("FillArea", typeof(RectTransform));
            fillAreaObj.transform.SetParent(containerObj.transform, false);
            RectTransform fillAreaRect = fillAreaObj.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(4f, 4f);
            fillAreaRect.offsetMax = new Vector2(-4f, -4f);

            // Fill bar
            GameObject fillObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(fillAreaObj.transform, false);
            RectTransform fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            Image fillImage = fillObj.GetComponent<Image>();
            fillImage.color = new Color(0.25f, 0.82f, 0.38f, 1f);
            fillImage.raycastTarget = false;

            // Value text
            GameObject textObj = new GameObject("ValueText", typeof(RectTransform), typeof(Text), typeof(Shadow));
            textObj.transform.SetParent(containerObj.transform, false);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text valueText = textObj.GetComponent<Text>();
            valueText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            valueText.fontSize = 15;
            valueText.fontStyle = FontStyle.Bold;
            valueText.alignment = TextAnchor.MiddleCenter;
            valueText.color = Color.white;
            valueText.text = "100 / 100";
            valueText.raycastTarget = false;

            Shadow shadow = textObj.GetComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(1f, -1f);

            // Controller component
            PlayerHealthBar healthBar = containerObj.AddComponent<PlayerHealthBar>();
            SerializedObject barSO = new SerializedObject(healthBar);
            barSO.FindProperty("targetHealth").objectReferenceValue = playerHealth;
            barSO.FindProperty("fillRect").objectReferenceValue = fillRect;
            barSO.FindProperty("fillImage").objectReferenceValue = fillImage;
            barSO.FindProperty("valueText").objectReferenceValue = valueText;
            barSO.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
