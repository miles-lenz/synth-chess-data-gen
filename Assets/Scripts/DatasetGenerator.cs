using UnityEngine;

public class DatasetGenerator : MonoBehaviour
{
    [Header("Dependencies")]
    public BoardGenerator chessSet;
    public EnvRandomizer environment;
    public SnapshotManager snapshotManager;

    [Header("Settings")]
    public int iterations = 1000;

    public void GenerateDataset()
    {
        snapshotManager.BeginBatch();

        for (int i = 0; i < iterations; i++)
        {
            environment.RandomizeEnv();
            string fen = chessSet.GenerateRandomBoard();

            snapshotManager.CaptureBatchItem(fen);
        }

        snapshotManager.EndBatch();
    }

    public void DebugRandomize()
    {
        environment.RandomizeEnv();
        chessSet.GenerateRandomBoard();
    }
}