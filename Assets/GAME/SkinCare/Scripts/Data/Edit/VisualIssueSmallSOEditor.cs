#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VisualIssueSmallSO))]
public class VisualIssueSmallSOEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        GUILayout.Space(10);

        VisualIssueSmallSO data = (VisualIssueSmallSO)target;

        if (GUILayout.Button("LOAD ALL", GUILayout.Height(35))) {
            data.LoadAllSprites();
        }
    }
}

#endif