using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    private Transform pieces;
    private Dictionary<char, GameObject> piecePrefabs;

    private const float SQUARE_SIZE = 0.05788808f;

    public string GenerateRandomBoard()
    {
        pieces = GameObject.Find("Chess Set").transform.Find("Pieces");
        PreloadPiecePrefabs();
        ClearPieces();

        List<char> pieceList = "RNBQKBNRPPPPPPPPrnbqkbnrpppppppp".ToCharArray().ToList();
        pieceList = pieceList.OrderBy(x => Random.value).ToList();

        int piecesToPlace = Random.Range(5, pieceList.Count + 1);

        char[,] board = new char[8, 8];

        List<int> positions = Enumerable.Range(0, 64).OrderBy(x => Random.value).ToList();

        for (int i = 0; i < piecesToPlace; i++)
        {
            int pos = positions[i];
            int r = pos / 8;
            int f = pos % 8;
            board[r, f] = pieceList[i];
        }

        StringBuilder fen = new();
        for (int rank = 7; rank >= 0; rank--)
        {
            int emptyCount = 0;
            for (int file = 0; file <= 7; file++)
            {
                char pieceChar = board[rank, file];

                if (pieceChar == '\0')
                {
                    emptyCount++;
                }
                else
                {
                    if (emptyCount > 0)
                    {
                        fen.Append(emptyCount);
                        emptyCount = 0;
                    }
                    fen.Append(pieceChar);
                    PlacePiecePhysical(pieceChar, file, rank);
                }
            }
            if (emptyCount > 0) fen.Append(emptyCount);
            if (rank > 0) fen.Append('/');
        }

        return fen.ToString();
    }

    private void PlacePiecePhysical(char pieceChar, int file, int rank)
    {
        if (piecePrefabs.TryGetValue(pieceChar, out GameObject prefab))
        {
            GameObject pieceObj = Instantiate(prefab, pieces);
            float xPos = file * SQUARE_SIZE;
            float zPos = rank * SQUARE_SIZE;

            float offset = 3.5f * SQUARE_SIZE;
            pieceObj.transform.localPosition = new Vector3(xPos - offset, 0, zPos - offset);
            pieceObj.transform.localRotation = Quaternion.Euler(-90f, Random.Range(0f, 360f), 0);

            float jitterAmount = SQUARE_SIZE / 10f;
            pieceObj.transform.localPosition += new Vector3(
                Random.Range(-jitterAmount, jitterAmount),
                0,
                Random.Range(-jitterAmount, jitterAmount)
            );
        }
    }

    public void ClearPieces()
    {
        int childCount = pieces.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(pieces.transform.GetChild(i).gameObject);
        }
    }

    private void PreloadPiecePrefabs()
    {
        piecePrefabs = new Dictionary<char, GameObject>();
        string validChars = "PNBRQKpnbrqk";

        foreach (char c in validChars)
        {
            string pieceName = GetPieceName(c);
            GameObject prefab = Resources.Load<GameObject>(pieceName);
            piecePrefabs.Add(c, prefab);
        }
    }

    private string GetPieceName(char fenChar)
    {
        string color = char.IsUpper(fenChar) ? "White" : "Black";
        string piece = char.ToLower(fenChar) switch
        {
            'p' => "Pawn",
            'r' => "Rook",
            'n' => "Knight",
            'b' => "Bishop",
            'q' => "Queen",
            'k' => "King",
            _ => "Unknown"
        };
        return $"{color}{piece}";
    }
}
