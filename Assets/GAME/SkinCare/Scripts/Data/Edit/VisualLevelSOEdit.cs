#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VisualLevelSO))]
public class VisualLevelSOEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        GUILayout.Space(10);

        VisualLevelSO data = (VisualLevelSO)target;

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Load BG", GUILayout.Height(30)))
            data.LoadBackgrounds();

        if (GUILayout.Button("Load Visual", GUILayout.Height(30)))
            data.LoadVisualMains();

        GUILayout.EndHorizontal();

        GUILayout.Space(5);

        if (GUILayout.Button("Load All Sprites", GUILayout.Height(30)))
            data.LoadAllSprites();
    }
}
#endif