using System;
using UnityEditor;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    public static class ConditionUtility
    {
        // Returns true if the condition is satisfied.
        // If the member does not exist, returns false and sets 'error'.
        public static bool Evaluate(SerializedProperty property, string condition, object expected, out string error)
        {
            error = null;
            object target = property.serializedObject.targetObject;

            if (!ReflectionUtility.TryGetMemberValue(target, condition, out object result))
            {
                error = $"Condition '{condition}' not found in '{target.GetType().Name}'.";
                return false;
            }

            if (expected != null)
                return AreEqual(result, expected);

            return result is bool b && b;
        }

        private static bool AreEqual(object a, object b)
        {
            if (IsNumber(a) && IsNumber(b))
                return Convert.ToDouble(a) == Convert.ToDouble(b);
            return Equals(a, b);
        }

        private static bool IsNumber(object o)
        {
            return o is int || o is float || o is double || o is long || o is short || o is byte;
        }
    }
}