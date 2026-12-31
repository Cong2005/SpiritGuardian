using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game01.Editor
{
    public static class T4SceneSetup
    {
        private const string MainScenePath = "Assets/_Game/Scenes/Main.unity";
        private const string PlayerPrefabPath = "Assets/_Game/Prefabs/Player.prefab";
        private const string EnemyPrefabPath = "Assets/_Game/Prefabs/Enemy.prefab";
        private const string EnemyMatPath = "Assets/_Game/Sprites/Enemy_Mat.mat";

        [MenuItem("Game01/Setup T4 Scene")]
        public static void SetupT4Scene()
        {
            Material enemyMat = CreateOrUpdateMaterial(EnemyMatPath, new Color(0.85f, 0.25f, 0.30f, 1f));

            UpdatePlayerPrefab();
            GameObject enemyPrefab = CreateOrUpdateEnemyPrefab(enemyMat);

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.path != MainScenePath)
            {
                activeScene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            }

            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogError("[T4SceneSetup] Không tìm thấy Player trong Main.unity!");
                return;
            }

            // Remove old Enemy instances so re-running stays clean
            GameObject existingEnemy = GameObject.Find("Enemy");
            while (existingEnemy != null)
            {
                Object.DestroyImmediate(existingEnemy);
                existingEnemy = GameObject.Find("Enemy");
            }

            GameObject enemyInstance = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab, activeScene);
            enemyInstance.name = "Enemy";
            enemyInstance.transform.position = new Vector3(-5f, 0f, 3f);

            EnemyChaser chaser = enemyInstance.GetComponent<EnemyChaser>();
            if (chaser != null)
            {
                SerializedObject chaserSO = new SerializedObject(chaser);
                chaserSO.FindProperty("target").objectReferenceValue = player.transform;
                chaserSO.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(activeScene);
            EditorSceneManager.SaveScene(activeScene);
            AssetDatabase.SaveAssets();

            Debug.Log("[T4SceneSetup] Đã thêm PlayerRespawn vào Player.prefab và đặt Enemy (đuổi theo, đánh 15 sát thương) vào Main.unity.");
        }

        private static void UpdatePlayerPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                PlayerRespawn respawn = root.GetComponent<PlayerRespawn>();
                if (respawn == null)
                {
                    respawn = root.AddComponent<PlayerRespawn>();
                }

                SerializedObject so = new SerializedObject(respawn);
                so.FindProperty("reloadDelay").floatValue = 0.6f;
                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static GameObject CreateOrUpdateEnemyPrefab(Material enemyMat)
        {
            GameObject enemy = new GameObject("Enemy");
            enemy.transform.position = Vector3.zero;

            CharacterController cc = enemy.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 0.8f, 0f);
            cc.height = 1.6f;
            cc.radius = 0.45f;
            cc.skinWidth = 0.04f;

            // Visual capsule without collider (CharacterController handles collisions)
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            Collider col = visual.GetComponent<Collider>();
            if (col != null)
            {
                Object.DestroyImmediate(col);
            }
            visual.transform.SetParent(enemy.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            visual.transform.localScale = new Vector3(0.9f, 0.8f, 0.9f);

            Renderer r = visual.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = enemyMat;
            }

            Health health = enemy.AddComponent<Health>();
            SerializedObject healthSO = new SerializedObject(health);
            healthSO.FindProperty("maxHealth").floatValue = 40f;
            healthSO.FindProperty("destroyOnDeath").boolValue = true;
            healthSO.ApplyModifiedPropertiesWithoutUndo();

            HitFlash flash = enemy.AddComponent<HitFlash>();
            SerializedObject flashSO = new SerializedObject(flash);
            flashSO.FindProperty("targetRenderer").objectReferenceValue = r;
            flashSO.FindProperty("flashColor").colorValue = Color.white;
            flashSO.FindProperty("flashDuration").floatValue = 0.1f;
            flashSO.FindProperty("punchScale").floatValue = 1.12f;
            flashSO.ApplyModifiedPropertiesWithoutUndo();

            EnemyChaser chaser = enemy.AddComponent<EnemyChaser>();
            SerializedObject chaserSO = new SerializedObject(chaser);
            chaserSO.FindProperty("moveSpeed").floatValue = 3.2f;
            chaserSO.FindProperty("attackRange").floatValue = 1.4f;
            chaserSO.FindProperty("attackDamage").floatValue = 15f;
            chaserSO.FindProperty("attackCooldown").floatValue = 1.0f;
            chaserSO.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPrefabPath);
            Object.DestroyImmediate(enemy);
            return savedPrefab;
        }

        private static Material CreateOrUpdateMaterial(string path, Color color)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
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
            mat.SetFloat("_Smoothness", 0.15f);
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
