using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace InventorySystem.EditorTools
{
    public static class ManagedReferenceListDrawer
    {
        public static void DrawList(SerializedProperty listProp, Type baseType, string label)
        {
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

            int removeIndex = -1;

            for (int i = 0; i < listProp.arraySize; i++)
            {
                SerializedProperty element = listProp.GetArrayElementAtIndex(i);

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                EditorGUILayout.BeginHorizontal();
                element.isExpanded = EditorGUILayout.Foldout(element.isExpanded, GetTitle(element), true);
                if (GUILayout.Button("Remove", GUILayout.Width(65)))
                    removeIndex = i;
                EditorGUILayout.EndHorizontal();

                if (element.isExpanded && element.managedReferenceValue != null)
                {
                    EditorGUI.indentLevel++;
                    DrawFields(element);
                    EditorGUI.indentLevel--;
                }

                EditorGUILayout.EndVertical();
            }

            if (removeIndex >= 0)
                listProp.DeleteArrayElementAtIndex(removeIndex);

            if (GUILayout.Button("Add " + ObjectNames.NicifyVariableName(baseType.Name)))
                ShowAddMenu(listProp.Copy(), baseType);
        }

        private static void DrawFields(SerializedProperty element)
        {
            object owner = element.managedReferenceValue;
            SerializedProperty child = element.Copy();
            SerializedProperty end = element.GetEndProperty();
            bool enterChildren = true;

            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false;

                Type nestedBaseType = GetManagedListElementType(owner, child);

                if (nestedBaseType != null)
                    DrawList(child.Copy(), nestedBaseType, ObjectNames.NicifyVariableName(child.name));
                else
                    EditorGUILayout.PropertyField(child, true);
            }
        }

        private static Type GetManagedListElementType(object owner, SerializedProperty property)
        {
            if (owner == null || !property.isArray || property.propertyType != SerializedPropertyType.Generic)
                return null;

            for (Type t = owner.GetType(); t != null; t = t.BaseType)
            {
                FieldInfo field = t.GetField(
                    property.name,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

                if (field == null)
                    continue;

                if (field.GetCustomAttribute<SerializeReference>() == null)
                    return null;

                Type fieldType = field.FieldType;

                if (fieldType.IsArray)
                    return fieldType.GetElementType();

                if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
                    return fieldType.GetGenericArguments()[0];

                return null;
            }

            return null;
        }

        private static void ShowAddMenu(SerializedProperty listProp, Type baseType)
        {
            GenericMenu menu = new GenericMenu();

            var types = TypeCache.GetTypesDerivedFrom(baseType)
                .Where(t => !t.IsAbstract && !t.IsGenericType && t.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(t => t.Name)
                .ToList();

            if (types.Count == 0)
                menu.AddDisabledItem(new GUIContent("No types found"));

            foreach (Type type in types)
            {
                menu.AddItem(new GUIContent(PrettyName(type.Name)), false, () => AddElement(listProp, type));
            }

            menu.ShowAsContext();
        }

        private static void AddElement(SerializedProperty listProp, Type type)
        {
            SerializedObject so = listProp.serializedObject;
            so.Update();

            listProp.arraySize++;
            SerializedProperty newElement = listProp.GetArrayElementAtIndex(listProp.arraySize - 1);
            newElement.managedReferenceValue = Activator.CreateInstance(type);
            newElement.isExpanded = true;

            so.ApplyModifiedProperties();
        }

        private static string GetTitle(SerializedProperty element)
        {
            string full = element.managedReferenceFullTypename;
            if (string.IsNullOrEmpty(full))
                return "Empty or missing type (remove me)";

            string typeName = full.Substring(full.LastIndexOf('.') + 1);
            return PrettyName(typeName);
        }

        private static string PrettyName(string typeName)
        {
            typeName = StripSuffix(typeName, "Fragment");
            typeName = StripSuffix(typeName, "Action");
            return ObjectNames.NicifyVariableName(typeName);
        }

        private static string StripSuffix(string value, string suffix)
        {
            return value.EndsWith(suffix) && value.Length > suffix.Length
                ? value.Substring(0, value.Length - suffix.Length)
                : value;
        }
    }
}