using Akaitokuroi.Indietoolkit.Attributes;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer
    {
        private const float FieldWidth = 45f;
        private const float Gap = 5f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Vector2)
            {
                EditorGUI.LabelField(position, label.text, "MinMaxSlider only works with Vector2.");
                return;
            }

            var attr = (MinMaxSliderAttribute)attribute;

            if (!TryGetLimits(attr, property, out float minLimit, out float maxLimit, out string error))
            {
                EditorGUI.LabelField(position, label.text, error);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);
            Rect rect = EditorGUI.PrefixLabel(position, label);

            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            Vector2 value = property.vector2Value;
            float min = value.x;
            float max = value.y;

            EditorGUI.BeginChangeCheck();

            if (attr.ShowFields)
            {
                Rect minRect = new Rect(rect.x, rect.y, FieldWidth, rect.height);
                Rect maxRect = new Rect(rect.xMax - FieldWidth, rect.y, FieldWidth, rect.height);
                Rect sliderRect = new Rect(minRect.xMax + Gap, rect.y, rect.width - 2 * FieldWidth - 2 * Gap, rect.height);

                min = EditorGUI.FloatField(minRect, min);
                EditorGUI.MinMaxSlider(sliderRect, ref min, ref max, minLimit, maxLimit);
                max = EditorGUI.FloatField(maxRect, max);
            }
            else
            {
                EditorGUI.MinMaxSlider(rect, ref min, ref max, minLimit, maxLimit);
            }

            if (EditorGUI.EndChangeCheck())
            {
                min = Mathf.Clamp(min, minLimit, maxLimit);
                max = Mathf.Clamp(max, min, maxLimit);
                property.vector2Value = new Vector2(min, max);
            }

            EditorGUI.indentLevel = oldIndent;
            EditorGUI.EndProperty();
        }

        private static bool TryGetLimits(MinMaxSliderAttribute attr, SerializedProperty property,
                                         out float minLimit, out float maxLimit, out string error)
        {
            minLimit = attr.Min;
            maxLimit = attr.Max;
            error = null;
            object target = property.serializedObject.targetObject;

            if (!string.IsNullOrEmpty(attr.RangeMember))
            {
                if (!ReflectionUtility.TryGetMemberValue(target, attr.RangeMember, out object value)
                    || !(value is Vector2 range))
                {
                    error = $"'{attr.RangeMember}' must be a Vector2 member.";
                    return false;
                }
                minLimit = range.x;
                maxLimit = range.y;
            }
            else if (!string.IsNullOrEmpty(attr.MinMember))
            {
                if (!ReflectionUtility.TryGetMemberValue(target, attr.MinMember, out object value)
                    || !TryToFloat(value, out minLimit))
                {
                    error = $"'{attr.MinMember}' must be a numeric member.";
                    return false;
                }
            }

            if (minLimit > maxLimit)
            {
                error = $"Invalid range: {minLimit} > {maxLimit}.";
                return false;
            }
            return true;
        }

        private static bool TryToFloat(object value, out float result)
        {
            switch (value)
            {
                case float f: result = f; return true;
                case int i: result = i; return true;
                case double d: result = (float)d; return true;
                default: result = 0f; return false;
            }
        }
    }
}