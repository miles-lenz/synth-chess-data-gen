using System.IO;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DatasetGenerator))]
public class DatasetGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DatasetGenerator dataGen = (DatasetGenerator)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Generate Dataset", GUILayout.Height(30)))
        {
            dataGen.GenerateDataset();
        }

        if (GUILayout.Button("Shuffle Board (Debug)", GUILayout.Height(30)))
        {
            dataGen.DebugRandomize();
        }

        if (GUILayout.Button("Clear Snapshots Folder", GUILayout.Height(30)))
        {

            bool confirm = EditorUtility.DisplayDialog(
                "Clear Snapshots Folder",
                $"Are you sure you want to delete ALL snapshots?",
                "Yes", "Cancel"
            );

            if (!confirm) return;

            string savePath = Path.Combine(Application.dataPath, "../Snapshots");
            savePath = Path.GetFullPath(savePath);

            string[] files = Directory.GetFiles(savePath);
            foreach (string file in files)
            {
                File.Delete(file);
            }

            Debug.Log("Snapshot directory sucessfully cleared.");
        }
    }
}