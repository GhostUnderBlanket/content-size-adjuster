using UnityEditor;
using UnityEngine;

namespace BlanketGhost.Tools.Editor
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(ContentSizeAdjuster))]
    public class ContentSizeAdjusterEditor : UnityEditor.Editor
    {
        SerializedProperty horizontalFit;
        SerializedProperty verticalFit;
        SerializedProperty childAdjusters;
        SerializedProperty autoAdjustOnEnable;
        
        private void OnEnable()
        {
            horizontalFit = serializedObject.FindProperty("horizontalFit");
            verticalFit = serializedObject.FindProperty("verticalFit");
            childAdjusters = serializedObject.FindProperty("childAdjusters");
            autoAdjustOnEnable = serializedObject.FindProperty("autoAdjustOnEnable");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            float totalWidth = EditorGUIUtility.currentViewWidth;
            float buttonWidth = (totalWidth / 2) - 12.5f;

            EditorGUILayout.PropertyField(horizontalFit);
            EditorGUILayout.PropertyField(verticalFit);
            EditorGUILayout.PropertyField(autoAdjustOnEnable);
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(childAdjusters, true);
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();
            {
                if (GUILayout.Button("Adjust Content Size", GUILayout.Height(20), GUILayout.Width(buttonWidth)))
                {
                    foreach (ContentSizeAdjuster adjuster in targets)
                    {
                        // Children are resized too, so record the whole hierarchy.
                        Undo.RegisterFullObjectHierarchyUndo(adjuster.gameObject, "Adjust Content Size");
                        adjuster.AdjustContentSizeImmediate();
                    }
                }
                if (GUILayout.Button("Get Child Adjusters", GUILayout.Height(20), GUILayout.Width(buttonWidth)))
                {
                    foreach (ContentSizeAdjuster adjuster in targets)
                    {
                        // Fill nested adjusters too, so one click sets up the whole tree.
                        ContentSizeAdjuster[] adjusters = adjuster.GetComponentsInChildren<ContentSizeAdjuster>(true);
                        Undo.RecordObjects(adjusters, "Get Child Adjusters");
                        foreach (ContentSizeAdjuster nested in adjusters)
                        {
                            nested.GetChildAdjusters();
                            EditorUtility.SetDirty(nested);
                        }
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            serializedObject.ApplyModifiedProperties();
        }
    }
}