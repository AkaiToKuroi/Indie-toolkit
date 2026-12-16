using Akaitokuroi.Indietoolkit.Attributes;
using System;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor.Attributes
{
    [CustomEditor(typeof(AttributeTest), true)]
    public class ButtonEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            DrawButtons();
        }

        private void DrawButtons()
        {
            MonoBehaviour mono = (MonoBehaviour)target;

            MethodInfo[] methods = mono.GetType().GetMethods(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly
            );

            foreach (MethodInfo method in methods)
            {
                ButtonAttribute attribute =
                    method.GetCustomAttribute<ButtonAttribute>();

                if (attribute == null ||
                    method.GetParameters().Length > 0)
                    continue;

                DrawButton(mono, method, attribute);
            }
        }

        private void DrawButton(MonoBehaviour mono, MethodInfo method, ButtonAttribute attribute)
        {
            string label = GetLabel(attribute, mono);
            float height = GetHeight(attribute);

            string icon = GetIcon(attribute.Icon);

            if (!string.IsNullOrEmpty(icon))
            {
                if (attribute.IconAlignment == IconAlignment.LeftOfText)
                    label = icon + " " + label;
                else
                    label = label + " " + icon;
            }

            GUIColorAttribute colorAttribute =
                method.GetCustomAttribute<GUIColorAttribute>();

            Color previousColor = GUI.color;
            Color previousBackgroundColor = GUI.backgroundColor;

            if (colorAttribute != null)
            {
                GUI.backgroundColor = colorAttribute.Color;
                GUI.color = Color.white;
            }

            bool clicked = GUILayout.Button(
                label,
                GUILayout.Height(height)
            );

            GUI.color = previousColor;
            GUI.backgroundColor = previousBackgroundColor;

            if (clicked)
            {
                Undo.RecordObject(mono, method.Name);

                method.Invoke(mono, null);

                EditorUtility.SetDirty(mono);
            }
        }

        private float GetHeight(ButtonAttribute attribute)
        {
            if (attribute.CustomHeight > 0)
                return attribute.CustomHeight;

            switch (attribute.Size)
            {
                case ButtonSizes.Small:
                    return 18f;

                case ButtonSizes.Medium:
                    return 22f;

                case ButtonSizes.Large:
                    return 31f;

                case ButtonSizes.Gigantic:
                    return 62f;

                default:
                    return 22f;
            }
        }

        private string GetLabel(
            ButtonAttribute attribute,
            object targetObject)
        {
            string label = attribute.Label;

            if (string.IsNullOrEmpty(label))
                return GetDefaultLabel(attribute);

            // Dynamic label: $FieldName
            if (label.StartsWith("$"))
            {
                string memberName = label.Substring(1);

                Type type = targetObject.GetType();

                FieldInfo field = type.GetField(
                    memberName,
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic
                );

                if (field != null)
                    return field.GetValue(targetObject)?.ToString();

                PropertyInfo property = type.GetProperty(
                    memberName,
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic
                );

                if (property != null)
                    return property.GetValue(targetObject)?.ToString();

                return memberName;
            }

            // Expression label: @...
            if (label.StartsWith("@"))
                return EvaluateExpression(label.Substring(1));

            return label;
        }

        private string EvaluateExpression(string expression)
        {
            // Supporta:
            // @"Expression label: " + DateTime.Now.ToString("HH:mm:ss")

            Match match = Regex.Match(
                expression,
                "^\\s*@?\"(.*?)\"\\s*\\+\\s*DateTime\\.Now\\.ToString\\(\"(.*?)\"\\)\\s*$"
            );

            if (match.Success)
            {
                string prefix = match.Groups[1].Value;
                string format = match.Groups[2].Value;

                return prefix + DateTime.Now.ToString(format);
            }

            return expression;
        }

        private string GetIcon(SdfIconType icon)
        {
            switch (icon)
            {
                case SdfIconType.Dice1Fill:
                    return "⚀";

                case SdfIconType.Dice2Fill:
                    return "⚁";

                default:
                    return "";
            }
        }


        private string GetDefaultLabel(ButtonAttribute attribute)
        {
            if (attribute.Icon != SdfIconType.None)
            {
                switch (attribute.IconAlignment)
                {
                    case IconAlignment.LeftOfText:
                        return "Left aligned icon button";

                    case IconAlignment.RightOfText:
                        return "Right aligned icon button";
                }
            }

            if (attribute.CustomHeight > 0)
                return $"Custom size button: {attribute.CustomHeight}";

            switch (attribute.Size)
            {
                case ButtonSizes.Small:
                    return "Small button";

                case ButtonSizes.Medium:
                    return "Medium button";

                case ButtonSizes.Large:
                    return "Large button";

                case ButtonSizes.Gigantic:
                    return "Gigantic button";

                default:
                    return "Button";
            }
        }

    }
}
