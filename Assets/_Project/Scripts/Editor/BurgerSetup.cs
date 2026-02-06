using UnityEngine;
using UnityEditor;
using Dinershow.Gameplay;

public class BurgerSetup : EditorWindow
{
    [MenuItem("Dinershow/Setup Burger Prefab")]
    public static void Setup()
    {
        string prefabPath = "Assets/_Project/Prefabs/GamePlay/PF_Food_Burger.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        if (prefab == null)
        {
            Debug.LogError($"Prefab not found at {prefabPath}!");
            return;
        }

        // 1. Add FoodNote Component
        string assetPath = AssetDatabase.GetAssetPath(prefab);
        using (var editScope = new PrefabUtility.EditPrefabContentsScope(assetPath))
        {
            GameObject prefabRoot = editScope.prefabContentsRoot;
            
            FoodNote note = prefabRoot.GetComponent<FoodNote>();
            if (note == null)
            {
                note = prefabRoot.AddComponent<FoodNote>();
                note.hitRadius = 0.5f;
                note.approachSpeed = 5.0f;
                note.perfectAngleTolerance = 15f;
                Debug.Log("Added FoodNote component to PF_Food_Burger.");
            }
            else
            {
                Debug.Log("FoodNote component already exists on PF_Food_Burger.");
            }
        }

        // 2. Assign to LaneDirector in Scene
        LaneDirector director = FindObjectOfType<LaneDirector>();
        if (director != null)
        {
            Undo.RecordObject(director, "Assign Burger Prefab");
            director.notePrefab = prefab;
            EditorUtility.SetDirty(director);
            Debug.Log("Assigned PF_Food_Burger to LaneDirector in the current scene.");
        }
        else
        {
            Debug.LogWarning("LaneDirector not found in the current scene. Please open the Gameplay scene.");
        }

        AssetDatabase.SaveAssets();
        Debug.Log("<color=green>Burger Setup Complete!</color>");
    }
}
