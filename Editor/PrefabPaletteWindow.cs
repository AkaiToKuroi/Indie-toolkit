
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit.Editor
{
    public class PrefabPaletteWindow : EditorWindow
    {
        private List<GameObject> prefabs = new List<GameObject>();
        private string folderPath = "Assets/GUIExercise/Prefabs";

        private const float CellSize = 74f;
        private const float CellSpacing = 10f;

        private int lastColumns = 1;
        private Vector2 scrollPosition;

        [MenuItem("Tools/Prefab Palette")]
        public static void OpenWindow()
        {
            GetWindow<PrefabPaletteWindow>("Prefab Palette");
        }

        private void OnEnable()
        {
            FillPalette();
        }

        private void OnGUI()
        {
            folderPath = EditorGUILayout.TextField(
                "Folder Path",
                folderPath
            );

            if (GUILayout.Button("Fill Palette"))
                FillPalette();

            EditorGUILayout.Space();

            EditorGUILayout.LabelField(
                "Prefabs in Palette",
                EditorStyles.boldLabel
            );

            scrollPosition = EditorGUILayout.BeginScrollView(
                scrollPosition
            );

            DrawGrid();

            EditorGUILayout.EndScrollView();

            if (AssetPreview.IsLoadingAssetPreviews())
                Repaint();
        }

        private void FillPalette()
        {
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                Debug.LogWarning($"Folder not found: {folderPath}");
                return;
            }

            string[] guids = AssetDatabase.FindAssets(
                "t:Prefab",
                new[] { folderPath }
            );

            prefabs.Clear();

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);

                GameObject prefab =
                    AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

                if (prefab != null)
                    prefabs.Add(prefab);
            }

            Repaint();
        }

        private void DrawGrid()
        {
            int count = prefabs.Count;

            if (count == 0)
            {
                EditorGUILayout.HelpBox(
                    "No prefabs found in the specified folder.",
                    MessageType.Warning
                );

                return;
            }

            Rect measure = GUILayoutUtility.GetRect(
                0, 0,
                GUILayout.ExpandWidth(true)
            );

            if (Event.current.type == EventType.Repaint)
            {
                lastColumns = Mathf.Max(
                    1,
                    Mathf.FloorToInt(
                        (measure.width + CellSpacing) /
                        (CellSize + CellSpacing)
                    )
                );
            }

            int columns = lastColumns;
            int rows = Mathf.CeilToInt(count / (float)columns);

            Rect grid = GUILayoutUtility.GetRect(
                0,
                rows * (CellSize + CellSpacing),
                GUILayout.ExpandWidth(true)
            );

            for (int i = 0; i < count; i++)
            {
                GameObject prefab = prefabs[i];

                if (prefab == null)
                    continue;

                int row = i / columns;
                int col = i % columns;

                Rect cell = new Rect(
                    grid.x + col * (CellSize + CellSpacing),
                    grid.y + row * (CellSize + CellSpacing),
                    CellSize,
                    CellSize
                );

                DrawCell(prefab, cell);
            }
        }

        private void DrawCell(GameObject prefab, Rect cell)
        {
            Texture2D preview =
                AssetPreview.GetAssetPreview(prefab) ??
                AssetPreview.GetMiniThumbnail(prefab);

            GUIContent content = new GUIContent(
                preview,
                prefab.name
            );

            if (GUI.Button(cell, content))
            {
                GameObject instance =
                    (GameObject)PrefabUtility.InstantiatePrefab(prefab);

                instance.transform.position = Vector3.zero;

                Undo.RegisterCreatedObjectUndo(
                    instance,
                    "Instantiate Prefab " + prefab.name
                );
            }
        }
    }
}
