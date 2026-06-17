using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "GAME/Data/VisualLevelSO", fileName = "VisualLevelSO")]
public class VisualLevelSO : ScriptableObject {
    [Header("Folder Path")]
    [SerializeField] private string bgFolder = "Assets/GAME/SkinCare/Data/Visual/BG";
    [SerializeField] private string visualMainFolder = "Assets/GAME/SkinCare/Data/Visual/VisualMain";

    [Header("Sprites")]
    [SerializeField] private Sprite[] backgrounds;
    [SerializeField] private Sprite[] visualMains;

    public int BackgroundCount => backgrounds == null ? 0 : backgrounds.Length;
    public int VisualMainCount => visualMains == null ? 0 : visualMains.Length;

#if UNITY_EDITOR

    [ContextMenu("Load Backgrounds")]
    public void LoadBackgrounds() {
        backgrounds = LoadFolder(bgFolder);

        SaveAsset();
    }

    [ContextMenu("Load Visual Mains")]
    public void LoadVisualMains() {
        visualMains = LoadFolder(visualMainFolder);

        SaveAsset();
    }

    [ContextMenu("Load All Sprites")]
    public void LoadAllSprites() {
        backgrounds = LoadFolder(bgFolder);
        visualMains = LoadFolder(visualMainFolder);

        SaveAsset();
    }

    private Sprite[] LoadFolder(string folderPath) {
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folderPath });

        Sprite[] sprites = new Sprite[guids.Length];

        for (int i = 0; i < guids.Length; i++) {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        return sprites;
    }

    private void SaveAsset() {
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }

#endif

    public Sprite GetBackground(int index) {
        return GetSprite(backgrounds, index);
    }

    public Sprite GetVisualMain(int index) {
        return GetSprite(visualMains, index);
    }

    public Sprite GetFirstBackground() {
        if (BackgroundCount == 0)
            return null;

        return backgrounds[0];
    }

    public Sprite GetLastBackground() {
        if (BackgroundCount == 0)
            return null;

        return backgrounds[backgrounds.Length - 1];
    }

    public Sprite GetFirstVisualMain() {
        if (VisualMainCount == 0)
            return null;

        return visualMains[0];
    }

    public Sprite GetLastVisualMain() {
        if (VisualMainCount == 0)
            return null;

        return visualMains[visualMains.Length - 1];
    }

    private Sprite GetSprite(Sprite[] sprites, int index) {
        if (sprites == null || sprites.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, sprites.Length - 1);

        return sprites[index];
    }
}