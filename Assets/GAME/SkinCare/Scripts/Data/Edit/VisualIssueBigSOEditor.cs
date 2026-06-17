#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VisualIssueBigSO))]
public class VisualIssueBigSOEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        GUILayout.Space(10);

        VisualIssueBigSO data = (VisualIssueBigSO)target;

        if (GUILayout.Button("Load Sprites", GUILayout.Height(30))) {
            data.LoadSprites();
        }
    }
}
#endif