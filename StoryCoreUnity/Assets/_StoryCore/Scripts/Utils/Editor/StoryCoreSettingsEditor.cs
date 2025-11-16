using CoreUtils.Editor;
using JetBrains.Annotations;
using StoryCore.Utils;
using StoryCore.VR;
using UnityEditor;
using UnityEngine;

namespace StoryCore.Editor {
    [CustomEditor(typeof(StoryCoreSettings))]
    public class StoryCoreSettingsEditor : Editor<StoryCoreSettings> {
        private SerializedProperty m_ManagerProperty;

        private void OnEnable() {
            if (!Target) {
                return;
            }

            Target.Manager = Target.Manager ? Target.Manager : FindObjectOfType<XRSetupManager>();
            Target.StoryTeller = Target.StoryTeller ? Target.StoryTeller : FindObjectOfType<StoryTeller>();
            m_ManagerProperty = serializedObject.FindProperty("m_Manager");
        }

        public override void OnInspectorGUI() {
            OnSettingsGUI();

            EditorGUILayout.Space(20);

            DrawPropertiesExcluding(serializedObject, "m_Index", "m_Manager");
            EditorGUILayout.PropertyField(m_ManagerProperty, new GUIContent("XR Setup Manager"));
            serializedObject.ApplyModifiedProperties();
        }

        [SettingsProvider, UsedImplicitly]
        private static SettingsProvider GetSettingsProvider() {
            return new SettingsProvider("Project/StoryCore", SettingsScope.Project) {guiHandler = searchContext => OnSettingsGUI()};
        }

        private static void OnSettingsGUI() {
            EditorGUILayout.HelpBox("NOTE: These settings only apply at editor time.", MessageType.Info);
            StoryCoreSettings.UseDebugInInk = EditorGUILayout.Toggle("Set 'debug' in Ink", StoryCoreSettings.UseDebugInInk);
            StoryCoreSettings.ForceSimulationMode = EditorGUILayout.Toggle("Force VR Simulator Mode (Deprecated)", StoryCoreSettings.ForceSimulationMode);
            StoryCoreSettings.EnableLogging = EditorGUILayout.Toggle("Enable StoryDebug.Log()", StoryCoreSettings.EnableLogging);
            StoryCoreSettings.DebugJump = EditorGUILayout.TextField("Debug Jump on Start", StoryCoreSettings.DebugJump);
        }
    }
}
