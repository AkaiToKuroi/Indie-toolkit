using System.Collections.Generic;
using UnityEngine;

namespace Akaitokuroi.Indietoolkit
{
    /// <summary>
    /// Model class for the Prefab Palette. This class is responsible for managing the prefab palette data in the GUI exercise.
    /// A palette is a list of prefabs that can be instantiated in the scene. The palette is created automatically by picking prefabs in a folder.
    /// The prefabs in the folder are added to the palette automatically. The user can then select a prefab from the palette and instantiate it in the scene in position 0.0.0.
    /// </summary>
    public class PrefabPalette : MonoBehaviour
    {
        [SerializeField] private string folderPath = "Assets/GUIExercise/Prefabs/";
        [SerializeField] private List<GameObject> prefabs = new List<GameObject>();

        public string FolderPath => folderPath;
        public List<GameObject> Prefabs => prefabs;

        public GameObject Instantiate(int index)
        {
            if (index >= 0 && index < prefabs.Count)
            {
                return Instantiate(prefabs[index], Vector3.zero, Quaternion.identity);
            }
            return null;
        }
    }
}