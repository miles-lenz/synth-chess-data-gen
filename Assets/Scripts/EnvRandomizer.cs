using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EnvRandomizer : MonoBehaviour
{
    public Transform chessBoard;
    public Volume volume;

    [Header("References")]
    public Material boardMaterial;
    public Material whitePieceMat;
    public Material blackPieceMat;

    public void RandomizeEnv()
    {
        RandomizeAppearance();
        RandomizeLighting();
        RandomizeCamera();
        RandomizePostProcessing();
    }

    private void RandomizeAppearance()
    {
        Color whiteBase = Color.HSVToRGB(
            Random.Range(0.08f, 0.16f), // Hue: Expanded towards orange (wood)
            Random.Range(0.1f, 0.40f),  // Saturation: Increased max to allow "wood" look
            Random.Range(0.7f, 1.00f)   // Value: Keep minimum high (0.7) to ensure contrast
        );
        whitePieceMat.color = whiteBase;

        Color blackBase = Color.HSVToRGB(Random.Range(0.0f, 1.0f), Random.Range(0.1f, 0.4f), Random.Range(0.1f, 0.3f));
        blackPieceMat.color = blackBase;

        int theme = Random.Range(0, 4);
        Color lightSquare, darkSquare;

        switch (theme)
        {
            case 0: // Classic Wood (Brown/Beige)
                lightSquare = GetRandomColor(35, 0.3f, 0.9f); // Beige
                darkSquare = GetRandomColor(30, 0.6f, 0.4f);  // Dark Brown
                break;
            case 1: // Tournament Green (White/Green)
                lightSquare = GetRandomColor(40, 0.1f, 0.95f); // Off-white
                darkSquare = GetRandomColor(140, 0.6f, 0.35f); // Forest Green
                break;
            case 2: // Slate/Blue (Grey/Blue)
                lightSquare = GetRandomColor(200, 0.05f, 0.9f); // Cool Grey
                darkSquare = GetRandomColor(210, 0.5f, 0.4f);   // Slate Blue
                break;
            default: // High Contrast (Black/White)
                lightSquare = Color.white * Random.Range(0.85f, 1.0f);
                darkSquare = Color.grey * Random.Range(0.1f, 0.3f);
                break;
        }

        // Apply to your custom shader
        // IMPORTANT: Ensure these string names match your Shader Graph properties exactly!
        boardMaterial.SetColor("_whiteSquareColor", lightSquare);
        boardMaterial.SetColor("_blackSquareColor", darkSquare);
    }

    private void RandomizeLighting()
    {
        Light light = GetComponentInChildren<Light>();

        float randomX = Random.Range(45f, 70f);
        float randomY = Random.Range(0f, 360f);
        light.transform.rotation = Quaternion.Euler(randomX, randomY, 0);

        Color warm = new(1f, 0.92f, 0.85f);
        Color cool = new(0.9f, 0.95f, 1f);
        light.color = Color.Lerp(warm, cool, Random.value);

        light.intensity = Random.Range(1.5f, 2.5f);

        if (Random.value > 0.5f)
        {
            light.shadows = LightShadows.Soft;
        }
        else
        {
            light.shadows = LightShadows.Hard;
        }

        light.shadowStrength = Random.Range(0.65f, 1.0f);
    }

    private void RandomizeCamera()
    {
        Renderer boardRenderer = chessBoard.GetComponent<Renderer>();
        float boardRadius = boardRenderer.bounds.extents.magnitude;
        Debug.Log(boardRenderer.bounds.size);

        float minAngleDegrees = 30f;
        float maxAngleDegrees = 85f;

        float fov = Random.Range(40f, 70f);  // default is 60
        float minFill = 0.7f;
        float maxFill = 0.9f;

        float randomFillPercent = Random.Range(minFill, maxFill);
        float requiredDistance = boardRadius / (Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * randomFillPercent);

        float minSin = Mathf.Sin(minAngleDegrees * Mathf.Deg2Rad);
        float maxSin = Mathf.Sin(maxAngleDegrees * Mathf.Deg2Rad);
        float y = Random.Range(minSin, maxSin);
        float planarRadius = Mathf.Sqrt(1 - y * y);
        float randomAngleRad = Random.Range(0, 2 * Mathf.PI);
        float x = planarRadius * Mathf.Cos(randomAngleRad);
        float z = planarRadius * Mathf.Sin(randomAngleRad);

        Vector3 randomDir = new(x, y, z);

        Camera.main.transform.position = chessBoard.position + (randomDir * requiredDistance);
        Camera.main.fieldOfView = fov;

        //Vector3 lookAtOffset = new(Random.Range(-0.1f, 0.1f), 0, Random.Range(-0.1f, 0.1f));
        Camera.main.transform.LookAt(chessBoard.position);

        //float noisyPitch = Random.Range(-1f, 1f); // Hand shaking up/down
        //float noisyYaw = Random.Range(-1f, 1f);   // Hand shaking left/right
        //float noisyRoll = Random.Range(-1f, 1f);  // Dutch Angle (increased from 2f)

        //Camera.main.transform.Rotate(noisyPitch, noisyYaw, noisyRoll);
    }

    private void RandomizePostProcessing()
    {
        if (volume.profile.TryGet(out FilmGrain grain))
        {
            grain.intensity.value = Random.Range(0.1f, 0.6f);
        }
        if (volume.profile.TryGet(out Vignette vignette))
        {
            vignette.intensity.value = Random.Range(0.2f, 0.45f);
        }
    }

    private Color GetRandomColor(float baseHue, float baseSat, float baseVal)
    {
        // Add random jitter
        float h = (baseHue + Random.Range(-15f, 15f)) / 360f; // Normalize to 0-1
        float s = Mathf.Clamp01(baseSat + Random.Range(-0.1f, 0.1f));
        float v = Mathf.Clamp01(baseVal + Random.Range(-0.1f, 0.1f));

        return Color.HSVToRGB(h, s, v);
    }
}
