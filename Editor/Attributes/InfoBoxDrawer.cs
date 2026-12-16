using Akaitokuroi.Indietoolkit.Attributes;
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(InfoBoxAttribute))]
    public class InfoBoxDrawer : PropertyDrawer
    {
        private const float BoxHeight = 38f;
        private const BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic;


        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var infoBox = (InfoBoxAttribute)attribute;
            BoxState state = Evaluate(property, out string error);

            if (state != BoxState.Hidden)
            {
                Rect boxRect = new Rect(position.x, position.y, position.width, BoxHeight);

                if (state == BoxState.Error)
                    EditorGUI.HelpBox(boxRect, error, UnityEditor.MessageType.Error);
                else
                    EditorGUI.HelpBox(boxRect, infoBox.message, (UnityEditor.MessageType)infoBox.messageType);

                float offset = BoxHeight + EditorGUIUtility.standardVerticalSpacing;
                position.y += offset;
                position.height -= offset;
            }

            EditorGUI.PropertyField(position, property, label, true);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float fieldHeight = EditorGUI.GetPropertyHeight(property, label, true);

            if (Evaluate(property, out _) == BoxState.Hidden)
                return fieldHeight;

            return BoxHeight + EditorGUIUtility.standardVerticalSpacing + fieldHeight;
        }

        private enum BoxState { Hidden, Visible, Error }
        private BoxState Evaluate(SerializedProperty property, out string error)
        {
            error = null;
            var infoBox = (InfoBoxAttribute)attribute;

            if (string.IsNullOrEmpty(infoBox.conditionBoolean))
                return BoxState.Visible;

            object target = property.serializedObject.targetObject;
            Type type = target.GetType();
            FieldInfo field = type.GetField(infoBox.conditionBoolean, Flags);

            if (field == null)
            {
                error = $"Field '{infoBox.conditionBoolean}' not found in '{type.Name}'.";
                return BoxState.Error;
            }
            if (field.FieldType != typeof(bool))
            {
                error = $"Field '{infoBox.conditionBoolean}' must be a boolean value.";
                return BoxState.Error;
            }

            return (bool)field.GetValue(target) ? BoxState.Visible : BoxState.Hidden;
        }
    }
}