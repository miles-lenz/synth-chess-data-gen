using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public class SnapshotManager : MonoBehaviour
{
    public Transform[] cornerAnchors;

    private readonly int width = 1024;
    private readonly int height = 1024;

    private string savePath;
    private Dictionary<string, MetadataData> metadataCache;

    public void BeginBatch()
    {
        savePath = Path.Combine(Application.dataPath, "../Snapshots");
        savePath = Path.GetFullPath(savePath);

        if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

        string metadataPath = Path.Combine(savePath, "metadata.json");

        if (File.Exists(metadataPath))
        {
            string jsonContent = File.ReadAllText(metadataPath);
            metadataCache = JsonConvert.DeserializeObject<Dictionary<string, MetadataData>>(jsonContent)
                            ?? new Dictionary<string, MetadataData>();
        }
        else
        {
            metadataCache = new Dictionary<string, MetadataData>();
        }
    }

    public void CaptureBatchItem(string fen)
    {
        string filename = $"{System.Guid.NewGuid()}.jpg";
        string fullPath = Path.Combine(savePath, filename);

        List<float[]> corners = CaptureScreenshotToFile(fullPath);

        if (!metadataCache.ContainsKey(filename))
        {
            metadataCache[filename] = new MetadataData();
        }
        metadataCache[filename].fen = fen;
        metadataCache[filename].corners = corners;
    }

    public void EndBatch()
    {
        string metadataPath = Path.Combine(savePath, "metadata.json");

        string newJson = JsonConvert.SerializeObject(metadataCache, Formatting.Indented);
        File.WriteAllText(metadataPath, newJson);

        Debug.Log($"Batch Complete. Total metadata entries: {metadataCache.Count}");

        metadataCache = null;
    }

    private List<float[]> CaptureScreenshotToFile(string path)
    {
        Camera cam = Camera.main;

        RenderTexture rt = new(width, height, 24);
        Texture2D screenShot = new(width, height, TextureFormat.RGB24, false);

        cam.targetTexture = rt;

        List<float[]> coordinates = GetImageCoordinates(cornerAnchors);

        cam.Render();
        RenderTexture.active = rt;
        screenShot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenShot.Apply();

        cam.targetTexture = null;
        RenderTexture.active = null;

        byte[] bytes = screenShot.EncodeToJPG(85);
        File.WriteAllBytes(path, bytes);

        DestroyImmediate(rt);
        DestroyImmediate(screenShot);

        return coordinates;
    }

    private List<float[]> GetImageCoordinates(Transform[] anchors)
    {
        List<float[]> pixelCorners = new();
        Camera cam = Camera.main;

        foreach (Transform anchor in anchors)
        {
            Vector3 viewportPos = cam.WorldToViewportPoint(anchor.position);

            float x = viewportPos.x * width;
            float y = (1.0f - viewportPos.y) * height;

            pixelCorners.Add(new float[] { x, y });
        }

        return pixelCorners;
    }

    [System.Serializable]
    private class MetadataData
    {
        public string fen;
        public List<float[]> corners;
    }
}