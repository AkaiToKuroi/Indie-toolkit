using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor
{
    [CustomEditor(typeof(CustomLight))]
    public class CustomLightEditor : UnityEditor.Editor
    {
        SavedBool showGeneral = new SavedBool("CustomLightEditor_showGeneral", true);
        SavedBool showShape = new SavedBool("CustomLightEditor_showShape", true);
        SavedBool showEmission = new SavedBool("CustomLightEditor_showEmission", true);
        SavedBool showRendering = new SavedBool("CustomLightEditor_showRendering", true);
        SavedBool showShadows = new SavedBool("CustomLightEditor_showShadows", true);

        //General
        SerializedProperty lightTypeProp;
        SerializedProperty modeProp;

        //Shape
        SerializedProperty innerSpotAngleProp;
        SerializedProperty outerSpotAngleProp;
        SerializedProperty shapeProp;
        SerializedProperty widthProp;
        SerializedProperty heightProp;

        //Emission
        SerializedProperty lightAppearenceProp;
        SerializedProperty colorProp;
        SerializedProperty filterProp;
        SerializedProperty temperatureProp;
        SerializedProperty intensityProp;
        SerializedProperty indirectMultiplierProp;
        SerializedProperty rangeProp;
        SerializedProperty cookieProp;

        //Rendering
        SerializedProperty renderingLayersProp;
        SerializedProperty cullingMaskProp;

        //Shadows
        SerializedProperty shadowTypeProp;
        SerializedProperty bakedShadowRadiusProp;
        SerializedProperty shadowResolutionProp;
        SerializedProperty customResolutionProp;
        SerializedProperty shadowStrengthProp;
        SerializedProperty shadowBiasTypeProp;
        SerializedProperty depthProp;
        SerializedProperty normalProp;
        SerializedProperty nearPlaneProp;
        SerializedProperty softShadowQualityProp;
        SerializedProperty customShadowLayersProp;
        SerializedProperty shadowLayersProp;

        static Gradient temperatureGradient;
        static Gradient TemperatureGradient
        {
            get
            {
                if (temperatureGradient == null)
                {
                    temperatureGradient = new Gradient();
                    temperatureGradient.SetKeys(
                        new[]
                        {
                    new GradientColorKey(new Color(0.937255f, 0.2235294f, 0.02352941f), 0f),
                    new GradientColorKey(new Color(1, 0.6078432f, 0.2431373f), 0.2f),
                    new GradientColorKey(Color.white, 0.4f),
                    new GradientColorKey(new Color(0.6588235f, 0.7725491f, 1f), 1f)
                        },
                        new[]
                        {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 1f)
                        });
                }
                return temperatureGradient;
            }
        }

        void OnEnable()
        {
            lightTypeProp = serializedObject.FindProperty("lightType");
            modeProp = serializedObject.FindProperty("mode");
            innerSpotAngleProp = serializedObject.FindProperty("innerSpotAngle");
            outerSpotAngleProp = serializedObject.FindProperty("outerSpotAngle");
            shapeProp = serializedObject.FindProperty("shape");
            widthProp = serializedObject.FindProperty("width");
            heightProp = serializedObject.FindProperty("height");
            lightAppearenceProp = serializedObject.FindProperty("lightAppearence");
            colorProp = serializedObject.FindProperty("color");
            filterProp = serializedObject.FindProperty("filter");
            temperatureProp = serializedObject.FindProperty("temperature");
            intensityProp = serializedObject.FindProperty("intensity");
            indirectMultiplierProp = serializedObject.FindProperty("indirectMultiplier");
            rangeProp = serializedObject.FindProperty("range");
            cookieProp = serializedObject.FindProperty("cookie");
            renderingLayersProp = serializedObject.FindProperty("renderingLayers");
            cullingMaskProp = serializedObject.FindProperty("cullingMask");
            shadowTypeProp = serializedObject.FindProperty("shadowType");
            bakedShadowRadiusProp = serializedObject.FindProperty("bakedShadowRadius");
            shadowResolutionProp = serializedObject.FindProperty("shadowResolution");
            customResolutionProp = serializedObject.FindProperty("customResolution");
            shadowStrengthProp = serializedObject.FindProperty("shadowStrength");
            shadowBiasTypeProp = serializedObject.FindProperty("shadowBiasType");
            depthProp = serializedObject.FindProperty("depth");
            normalProp = serializedObject.FindProperty("normal");
            nearPlaneProp = serializedObject.FindProperty("nearPlane");
            softShadowQualityProp = serializedObject.FindProperty("softShadowQuality");
            customShadowLayersProp = serializedObject.FindProperty("customShadowLayers");
            shadowLayersProp = serializedObject.FindProperty("shadowLayers");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawGeneral();
            if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Spot || lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Area)
            {
                DrawShape();
            }
            DrawEmission();
            DrawRendering();
            DrawShadows();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawGeneral()
        {
            showGeneral.value = CoreEditorUtils.DrawHeaderFoldout("General", showGeneral.value);
            if (showGeneral.value)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(lightTypeProp, new GUIContent("Type"));
                if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Area)
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUILayout.EnumPopup("Mode", CustomLight.Mode.Baked);
                    }
                    modeProp.enumValueIndex = (int)CustomLight.Mode.Baked;
                }
                else
                {
                    EditorGUILayout.PropertyField(modeProp);
                }
                EditorGUI.indentLevel--;
            }
        }

        private void DrawShape()
        {
            showShape.value = CoreEditorUtils.DrawHeaderFoldout("Shape", showShape.value);
            if (showShape.value)
            {
                EditorGUI.indentLevel++;
                if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Spot)
                {
                    DrawInnerOuterSpotAngle();
                }
                else if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Area)
                {
                    EditorGUILayout.PropertyField(shapeProp);
                    EditorGUILayout.PropertyField(widthProp);
                    EditorGUILayout.PropertyField(heightProp);
                }
                EditorGUI.indentLevel--;
            }
        }

        private void DrawEmission()
        {
            showEmission.value = CoreEditorUtils.DrawHeaderFoldout("Emission", showEmission.value);
            if (showEmission.value)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(lightAppearenceProp);
                if (lightAppearenceProp.enumValueIndex == (int)CustomLight.LightAppearence.Color)
                {
                    EditorGUILayout.PropertyField(colorProp);
                }
                else if (lightAppearenceProp.enumValueIndex == (int)CustomLight.LightAppearence.FilterAndTemperature)
                {
                    EditorGUILayout.PropertyField(filterProp);
                    DrawTemperature();
                }
                EditorGUILayout.PropertyField(intensityProp);
                EditorGUILayout.PropertyField(indirectMultiplierProp);
                if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Point || lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Spot)
                {
                    EditorGUILayout.PropertyField(rangeProp);
                    if (modeProp.enumValueIndex == (int)CustomLight.Mode.Realtime)
                    {
                        EditorGUILayout.HelpBox("Realtime indirect bounce shadowing is only supported for Directional light.", MessageType.Warning);
                    }
                }
                if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Spot || lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Directional)
                {
                    DrawCookie();
                }
                EditorGUI.indentLevel--;
            }
        }

        private void DrawRendering()
        {
            showRendering.value = CoreEditorUtils.DrawHeaderFoldout("Rendering", showRendering.value);
            if (showRendering.value)
            {
                EditorGUI.indentLevel++;
                if (modeProp.enumValueIndex == (int)CustomLight.Mode.Realtime || modeProp.enumValueIndex == (int)CustomLight.Mode.Mixed)
                {
                    EditorGUILayout.PropertyField(renderingLayersProp);
                }
                EditorGUILayout.PropertyField(cullingMaskProp);
                EditorGUI.indentLevel--;
            }
        }

        private void DrawShadows()
        {
            showShadows.value = CoreEditorUtils.DrawHeaderFoldout("Shadows", showShadows.value);
            if (showShadows.value)
            {
                EditorGUI.indentLevel++;
                if (lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Spot || lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Directional || lightTypeProp.enumValueIndex == (int)CustomLight.LightType.Point)
                {
                    EditorGUILayout.PropertyField(shadowTypeProp);
                }
                if (shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.SoftShadows)
                {
                    EditorGUILayout.PropertyField(bakedShadowRadiusProp);
                }
                else if (shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.HardShadows)
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUILayout.FloatField("Baked Shadow Radius", 0f);
                    }
                }
                if (modeProp.enumValueIndex != (int)CustomLight.Mode.Baked)
                {
                    EditorGUILayout.LabelField("Realtime Shadows", EditorStyles.boldLabel);
                    EditorGUI.indentLevel++;
                    if (shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.HardShadows || shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.SoftShadows)
                    {
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.PropertyField(shadowResolutionProp, new GUIContent("Resolution"));
                        CustomLight.ShadowResolutionType shadowResolution = (CustomLight.ShadowResolutionType)shadowResolutionProp.enumValueIndex;
                        switch (shadowResolution)
                        {
                            case CustomLight.ShadowResolutionType.Custom:
                                EditorGUI.BeginChangeCheck();
                                int value = EditorGUI.DelayedIntField(EditorGUILayout.GetControlRect(), customResolutionProp.intValue);
                                if (EditorGUI.EndChangeCheck())
                                {
                                    value = Mathf.Clamp(Mathf.NextPowerOfTwo(value), 128, 1073741824);
                                    customResolutionProp.intValue = Mathf.Clamp(Mathf.NextPowerOfTwo(value), 128, 1073741824);
                                }
                                break;
                            case CustomLight.ShadowResolutionType.Low:
                                EditorGUILayout.LabelField("256 (PC_RPAsset)");
                                break;
                            case CustomLight.ShadowResolutionType.Medium:
                                EditorGUILayout.LabelField("512 (PC_RPAsset)");
                                break;
                            case CustomLight.ShadowResolutionType.High:
                                EditorGUILayout.LabelField("1024 (PC_RPAsset)");
                                break;
                        }
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.Slider(shadowStrengthProp, 0, 1, "Strength");
                        EditorGUILayout.PropertyField(shadowBiasTypeProp, new GUIContent("Bias"));
                        if (shadowBiasTypeProp.enumValueIndex == (int)CustomLight.ShadowBiasType.Custom)
                        {
                            EditorGUI.indentLevel++;
                            EditorGUILayout.Slider(depthProp, 0, 10, "Depth");
                            EditorGUILayout.Slider(normalProp, 0, 10, "Normal");
                            EditorGUI.indentLevel--;
                        }
                        EditorGUILayout.Slider(nearPlaneProp, 0, 10, "Near Plane");
                        EditorGUI.indentLevel--;
                    }
                    if (shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.SoftShadows)
                    {
                        EditorGUILayout.Slider(softShadowQualityProp, 0, 1, "Quality");
                    }
                    if (shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.HardShadows || shadowTypeProp.enumValueIndex == (int)CustomLight.ShadowType.SoftShadows)
                    {
                        EditorGUILayout.PropertyField(customShadowLayersProp);
                        if (customShadowLayersProp.boolValue)
                        {
                            EditorGUILayout.PropertyField(shadowLayersProp);
                        }
                    }
                }
                EditorGUI.indentLevel--;
            }
        }

        void DrawInnerOuterSpotAngle()
        {
            const float fieldWidth = 45f;
            const float gap = 5f;

            float inner = innerSpotAngleProp.floatValue;
            float outer = outerSpotAngleProp.floatValue;

            Rect rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, new GUIContent("Inner / Outer Spot Angle"));

            Rect innerRect = new Rect(rect.x, rect.y, fieldWidth, rect.height);
            Rect outerRect = new Rect(rect.xMax - fieldWidth, rect.y, fieldWidth, rect.height);
            Rect sliderRect = new Rect(innerRect.xMax + gap, rect.y,
                                       rect.width - 2 * fieldWidth - 2 * gap, rect.height);

            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            EditorGUI.BeginChangeCheck();

            inner = EditorGUI.FloatField(innerRect, inner);
            EditorGUI.MinMaxSlider(sliderRect, ref inner, ref outer, 0f, 179f);
            outer = EditorGUI.FloatField(outerRect, outer);

            if (EditorGUI.EndChangeCheck())
            {
                outer = Mathf.Clamp(outer, 1f, 179f);
                inner = Mathf.Clamp(inner, 0f, outer);
                innerSpotAngleProp.floatValue = inner;
                outerSpotAngleProp.floatValue = outer;
            }

            EditorGUI.indentLevel = oldIndent;
        }

        void DrawTemperature()
        {
            const float kelvinLabelWidth = 50f;
            const float gap = 0f;

            // Riga 1: etichetta + barra a tutta larghezza
            Rect rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, new GUIContent("Temperature"));

            Rect barRect = new Rect(rect.x, rect.y, rect.width, rect.height);

            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            int id = GUIUtility.GetControlID(FocusType.Passive);
            Event e = Event.current;

            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (e.button == 0 && barRect.Contains(e.mousePosition))
                    {
                        GUIUtility.hotControl = id;
                        SetTemperatureFromMouse(barRect, e.mousePosition.x);
                        e.Use();
                    }
                    break;

                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == id)
                    {
                        SetTemperatureFromMouse(barRect, e.mousePosition.x);
                        e.Use();
                    }
                    break;

                case EventType.MouseUp:
                    if (GUIUtility.hotControl == id)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;

                case EventType.Repaint:
                    GUI.DrawTexture(barRect, GetGradientTexture(), ScaleMode.StretchToFill);

                    float t = Mathf.InverseLerp(CustomLight.minTemperature, CustomLight.maxTemperature, temperatureProp.floatValue);
                    float x = barRect.x + t * barRect.width;
                    EditorGUI.DrawRect(new Rect(x - 2f, barRect.y - 2f, 4f, barRect.height + 4f), Color.white);
                    EditorGUI.DrawRect(new Rect(x - 1f, barRect.y - 2f, 2f, barRect.height + 4f), Color.black);
                    break;
            }

            EditorGUI.indentLevel = oldIndent;

            // Riga 2: campo numerico sotto la barra + label "Kelvin" a destra
            Rect row = EditorGUILayout.GetControlRect();
            row = EditorGUI.PrefixLabel(row, GUIContent.none);

            Rect fieldRect = new Rect(row.x + 130f, row.y, row.width - kelvinLabelWidth - gap - 130f, row.height);
            Rect unitRect = new Rect(fieldRect.xMax - 10f, row.y, kelvinLabelWidth, row.height + 4f);

            EditorGUI.BeginChangeCheck();
            float value = EditorGUI.FloatField(fieldRect, temperatureProp.floatValue);
            if (EditorGUI.EndChangeCheck())
                temperatureProp.floatValue = Mathf.Clamp(value, CustomLight.minTemperature, CustomLight.maxTemperature);

            EditorGUI.LabelField(unitRect, "Kelvin");
        }

        void SetTemperatureFromMouse(Rect barRect, float mouseX)
        {
            float t = Mathf.InverseLerp(barRect.x, barRect.xMax, mouseX);
            temperatureProp.floatValue = Mathf.Round(Mathf.Lerp(CustomLight.minTemperature, CustomLight.maxTemperature, t));
            GUI.changed = true;
            Repaint();
        }

        Texture2D gradientTex;
        Texture2D GetGradientTexture()
        {
            if (gradientTex == null)
            {
                const int width = 128;
                gradientTex = new Texture2D(width, 1, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                for (int i = 0; i < width; i++)
                    gradientTex.SetPixel(i, 0, TemperatureGradient.Evaluate(i / (width - 1f)));
                gradientTex.Apply();
            }
            return gradientTex;
        }

        // Small texture square + label, like the Light's Cookie slot. Click opens the object picker.
        // shortcut: no drag-and-drop onto the square, add DragAndDrop handling if needed.
        void DrawCookie()
        {
            Rect r = EditorGUI.IndentedRect(EditorGUILayout.GetControlRect());
            int pickerId = GUIUtility.GetControlID(FocusType.Passive);
            var thumb = new Rect(r.x, r.y + 1f, 16f, 16f);
            var tex = cookieProp.objectReferenceValue as Texture;

            GUI.Box(thumb, GUIContent.none, EditorStyles.objectFieldThumb);
            if (tex != null)
                GUI.DrawTexture(new Rect(thumb.x + 1f, thumb.y + 1f, 14f, 14f), tex, ScaleMode.ScaleToFit);
            EditorGUI.LabelField(new Rect(thumb.xMax + 4f, r.y, r.width - 20f, r.height), "Cookie");

            Event e = Event.current;
            if (e.type == EventType.MouseDown && thumb.Contains(e.mousePosition))
            {
                EditorGUIUtility.ShowObjectPicker<Texture>(tex, false, "", pickerId);
                e.Use();
            }
            if (e.commandName == "ObjectSelectorUpdated" && EditorGUIUtility.GetObjectPickerControlID() == pickerId)
                cookieProp.objectReferenceValue = EditorGUIUtility.GetObjectPickerObject() as Texture;
        }

        void OnDisable()
        {
            if (gradientTex != null)
                DestroyImmediate(gradientTex);
        }
    }

    class SavedBool
    {
        readonly string key;
        readonly bool defaultValue;

        public SavedBool(string key, bool defaultValue)
        {
            this.key = key;
            this.defaultValue = defaultValue;
        }

        public bool value
        {
            get => SessionState.GetBool(key, defaultValue);
            set => SessionState.SetBool(key, value);
        }
    }
}
