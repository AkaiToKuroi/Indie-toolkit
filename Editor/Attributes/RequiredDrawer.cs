using Akaitokuroi.Indietoolkit.Attributes;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(RequiredAttribute))]
    public class RequiredDrawer : PropertyDrawer
    {
        private const float BoxHeight = 38f;

        private static bool IsMissing(SerializedProperty property)
        {
            return property.propertyType == SerializedPropertyType.ObjectReference
                && property.objectReferenceValue == null;
        }

        private string BuildMessage(SerializedProperty property)
        {
            var attr = (RequiredAttribute)attribute;

            if (string.IsNullOrEmpty(attr.Message))
                return $"{property.displayName} is required.";

            if (attr.Message.StartsWith("$"))
            {
                string memberName = attr.Message.Substring(1);
                if (ReflectionUtility.TryGetMemberValue(property.serializedObject.targetObject, memberName, out object value)
                    && value is string s)
                    return s;

                return $"Member '{memberName}' not found or not a string.";
            }

            return attr.Message;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float fieldHeight = EditorGUI.GetPropertyHeight(property, label, true);

            if (!IsMissing(property))
                return fieldHeight;

            return BoxHeight + EditorGUIUtility.standardVerticalSpacing + fieldHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsMissing(property))
            {
                Rect boxRect = new Rect(position.x, position.y, position.width, BoxHeight);
                EditorGUI.HelpBox(boxRect, BuildMessage(property), UnityEditor.MessageType.Error);

                float offset = BoxHeight + EditorGUIUtility.standardVerticalSpacing;
                position.y += offset;
                position.height -= offset;
            }

            EditorGUI.PropertyField(position, property, label, true);
        }
    }
}