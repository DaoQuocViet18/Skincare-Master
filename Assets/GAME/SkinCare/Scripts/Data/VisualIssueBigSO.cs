using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "GAME/Data/VisualIssueBigSO", fileName = "VisualIssueBigSO")]
public class VisualIssueBigSO : ScriptableObject {
    [Header("Folder Path")]
    [SerializeField] private string issueBigFolder = "Assets/GAME/SkinCare/Data/Visual/IssueBig";

    [Header("Sprites")]
    [SerializeField] private Sprite[] sprites;

    public int Count => sprites == null ? 0 : sprites.Length;

#if UNITY_EDITOR

    public void LoadSprites() {
        sprites = LoadFolder(issueBigFolder);

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();

        Debug.Log($"Loaded {Count} sprites", this);
    }

    private Sprite[] LoadFolder(string folderPath) {
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folderPath });

        Sprite[] result = new Sprite[guids.Length];

        for (int i = 0; i < guids.Length; i++) {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
            result[i] = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        return result;
    }

#endif

    public Sprite Get(int index) {
        if (sprites == null || sprites.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, sprites.Length - 1);
        return sprites[index];
    }

    public Sprite GetFirst() {
        if (Count == 0)
            return null;

        return sprites[0];
    }

    public Sprite GetLast() {
        if (Count == 0)
            return null;

        return sprites[sprites.Length - 1];
    }

    public Sprite[] GetAll() {
        return sprites;
    }
}