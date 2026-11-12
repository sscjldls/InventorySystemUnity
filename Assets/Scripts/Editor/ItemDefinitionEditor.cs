using UnityEditor;

namespace InventorySystem.EditorTools
{
    [CustomEditor(typeof(ItemDefinition))]
    public class ItemDefinitionEditor : UnityEditor.Editor
    {
        private SerializedProperty fragmentsProp;

        private void OnEnable()
        {
            fragmentsProp = serializedObject.FindProperty("fragments");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Everything except the script field and the fragments list is drawn normally.
            DrawPropertiesExcluding(serializedObject, "m_Script", "fragments");

            EditorGUILayout.Space(8);
            ManagedReferenceListDrawer.DrawList(fragmentsProp, typeof(ItemFragment), "Fragments");

            serializedObject.ApplyModifiedProperties();
        }
    }
}