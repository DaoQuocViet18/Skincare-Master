using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "GAME/Data/SkinCareToolSO", fileName = "SkinCareToolSO")]
public class SkinCareToolSO : ScriptableObject {
    [Header("Folder Path")]
    [SerializeField]
    private string skinCareFolder = "Assets/GAME/SkinCare/Data/Prefabs/SkinCareTool";

    [Header("Tools")]
    [SerializeField]
    private ASkinCareTool[] skinCareTools;

    public int Count => skinCareTools == null ? 0 : skinCareTools.Length;

#if UNITY_EDITOR

    public void LoadTools() {
        string[] guids = AssetDatabase.FindAssets(
            "t:Prefab",
            new[] { skinCareFolder });

        skinCareTools = new ASkinCareTool[guids.Length];

        for (int i = 0; i < guids.Length; i++) {
            string assetPath =
                AssetDatabase.GUIDToAssetPath(guids[i]);

            GameObject prefab =
                AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            if (prefab == null)
                continue;

            skinCareTools[i] = prefab.GetComponent<ASkinCareTool>();
        }

        SaveAsset();

        Debug.Log($"Loaded {Count} SkinCare Tools", this);
    }

    private void SaveAsset() {
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }

#endif

    public ASkinCareTool Get(int index) {
        if (skinCareTools == null || skinCareTools.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, skinCareTools.Length - 1);

        return skinCareTools[index];
    }

    public T Get<T>() where T : ASkinCareTool {
        if (skinCareTools == null)
            return null;

        for (int i = 0; i < skinCareTools.Length; i++) {
            if (skinCareTools[i] is T tool)
                return tool;
        }

        return null;
    }

    public ASkinCareTool Get(string toolName) {
        if (skinCareTools == null)
            return null;

        for (int i = 0; i < skinCareTools.Length; i++) {
            ASkinCareTool tool = skinCareTools[i];

            if (tool == null)
                continue;

            if (tool.name == toolName)
                return tool;
        }

        return null;
    }
}