#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SkinCareToolSO))]
public class SkinCareToolSOEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        GUILayout.Space(10);

        SkinCareToolSO data = (SkinCareToolSO)target;
        if (GUILayout.Button("LOAD TOOLS", GUILayout.Height(35))) {
            data.LoadTools();
        }
    }
}

#endif