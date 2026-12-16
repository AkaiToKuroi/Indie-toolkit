using Akaitokuroi.Indietoolkit.Attributes;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(HideIfAttribute))]
    public class HideIfDrawer : PropertyDrawer
    {
        private bool IsVisible(SerializedProperty property)
        {
            var attr = (HideIfAttribute)attribute;
            bool result = ConditionUtility.Evaluate(property, attr.Condition, attr.Value, out string error);
            return error != null || !result;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsVisible(property))
                EditorGUI.PropertyField(position, property, label, true);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return IsVisible(property) ? EditorGUI.GetPropertyHeight(property, label, true) : 0f;
        }
    }
}