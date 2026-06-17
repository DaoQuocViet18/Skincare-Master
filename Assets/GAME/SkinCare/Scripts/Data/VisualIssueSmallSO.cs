using System;
using System.IO;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(menuName = "GAME/Data/VisualIssueSmallSO", fileName = "VisualIssueSmallSO")]
public class VisualIssueSmallSO : ScriptableObject {
    [Header("Root Folder")]
    [SerializeField]
    private string issueRootFolder =
        "Assets/GAME/SkinCare/Data/Visual/IssueSmall";

    [Header("Sub Folder Names")]
    [SerializeField] private string beforeFolderName = "BeforeSprite";
    [SerializeField] private string progressFolderName = "ProgressSprite";
    [SerializeField] private string completeFolderName = "CompleteSprite";
    [SerializeField] private string overlayFolderName = "OverlaySprite";

    [Header("Load Range")]
    [SerializeField] private int startIndex = 0;
    [SerializeField] private int endIndex = -1;

    [Header("Data")]
    [SerializeField] private IssueSmallSprite[] issueSmallSprites;

    public int Count => issueSmallSprites == null ? 0 : issueSmallSprites.Length;

#if UNITY_EDITOR

    public void LoadAllSprites() {
        string[] issueFolders = Directory.GetDirectories(issueRootFolder);

        Array.Sort(issueFolders);

        int from = Mathf.Max(0, startIndex);

        int to = endIndex < 0
            ? issueFolders.Length - 1
            : Mathf.Min(endIndex, issueFolders.Length - 1);

        if (from > to) {
            Debug.LogWarning($"Invalid range: {from} -> {to}", this);
            return;
        }

        int count = to - from + 1;

        issueSmallSprites = new IssueSmallSprite[count];

        int dataIndex = 0;

        for (int i = from; i <= to; i++) {
            string issueFolder = issueFolders[i];

            issueSmallSprites[dataIndex] = new IssueSmallSprite(
                i,
                Path.GetFileName(issueFolder),

                LoadFolder(GetFolderPath(issueFolder, beforeFolderName)),
                LoadFolder(GetFolderPath(issueFolder, progressFolderName)),
                LoadFolder(GetFolderPath(issueFolder, completeFolderName)),
                LoadFolder(GetFolderPath(issueFolder, overlayFolderName))
            );

            dataIndex++;
        }

        SaveAsset();

        Debug.Log($"Loaded {count} Issues ({from} -> {to})", this);
    }

    private string GetFolderPath(string root, string child) {
        return Path.Combine(root, child).Replace("\\", "/");
    }

    private Sprite[] LoadFolder(string folderPath) {
        string[] guids = AssetDatabase.FindAssets(
            "t:Sprite",
            new[] { folderPath });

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

    public IssueSmallSprite Get(int index) {
        if (issueSmallSprites == null || issueSmallSprites.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, issueSmallSprites.Length - 1);

        return issueSmallSprites[index];
    }

    public IssueSmallSprite Get(string issueName) {
        if (issueSmallSprites == null)
            return null;

        for (int i = 0; i < issueSmallSprites.Length; i++) {
            if (string.Equals(
                issueSmallSprites[i].IssueName,
                issueName,
                StringComparison.OrdinalIgnoreCase)) {
                return issueSmallSprites[i];
            }
        }

        return null;
    }

    public IssueSmallSprite GetById(int id) {
        if (issueSmallSprites == null)
            return null;

        for (int i = 0; i < issueSmallSprites.Length; i++) {
            if (issueSmallSprites[i].Id == id)
                return issueSmallSprites[i];
        }

        return null;
    }
}

[Serializable]
public class IssueSmallSprite {
    [SerializeField] private int id;
    [SerializeField] private string issueName;

    [SerializeField] private Sprite[] beforeSprites;
    [SerializeField] private Sprite[] progressSprites;
    [SerializeField] private Sprite[] completeSprites;
    [SerializeField] private Sprite[] overlaySprites;

    public int Id => id;
    public string IssueName => issueName;

    public Sprite[] BeforeSprites => beforeSprites;
    public Sprite[] ProgressSprites => progressSprites;
    public Sprite[] CompleteSprites => completeSprites;
    public Sprite[] OverlaySprites => overlaySprites;

    public IssueSmallSprite() { }

    public IssueSmallSprite(int id, string issueName, Sprite[] beforeSprites, Sprite[] progressSprites, Sprite[] completeSprites, Sprite[] overlaySprites) {
        this.id = id;
        this.issueName = issueName;
        this.beforeSprites = beforeSprites;
        this.progressSprites = progressSprites;
        this.completeSprites = completeSprites;
        this.overlaySprites = overlaySprites;
    }

    public Sprite GetBefore(int index) {
        return GetSprite(beforeSprites, index);
    }

    public Sprite GetProgress(int index) {
        return GetSprite(progressSprites, index);
    }

    public Sprite GetComplete(int index) {
        return GetSprite(completeSprites, index);
    }

    public Sprite GetOverlay(int index) {
        return GetSprite(overlaySprites, index);
    }

    private Sprite GetSprite(Sprite[] sprites, int index) {
        if (sprites == null || sprites.Length == 0)
            return null;

        index = Mathf.Clamp(index, 0, sprites.Length - 1);

        return sprites[index];
    }
}