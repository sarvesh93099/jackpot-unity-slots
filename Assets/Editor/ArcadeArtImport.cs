using UnityEditor;
using UnityEngine;

// Preserve the native pixel grid, especially on the small BAR and cherry icons.
public sealed class ArcadeArtImport : AssetPostprocessor
{
    private bool Cabinet => assetPath == "Assets/UI/Resources/slot-machine4.png";
    private bool ArcadeArt => assetPath.StartsWith("Assets/UI/Resources/slot-");

    private void OnPreprocessTexture()
    {
        if (!ArcadeArt) return;
        var settings = (TextureImporter)assetImporter;
        settings.npotScale = TextureImporterNPOTScale.None;
        settings.alphaIsTransparency = true;
        settings.wrapMode = TextureWrapMode.Clamp;
        settings.textureCompression = TextureImporterCompression.Uncompressed;
        settings.mipmapEnabled = true;
        settings.mipMapBias = -.45f;
    }

    private void OnPostprocessTexture(Texture2D texture)
    {
        if (!Cabinet || texture.width != 816 || texture.height != 624) return;
        // The supplied cabinet is a rectangular tile. Mask its backing above
        // the curved sign for a free-standing marquee; the source PNG stays intact.
        var pixels = texture.GetPixels32();
        for (int y = 0; y < 180; y++)
        {
            float dy = (y - 212f) / 212f;
            float halfWidth = 277 * Mathf.Sqrt(1 - dy * dy);
            for (int x = 0; x < texture.width; x++)
            {
                if (Mathf.Abs(x - 412) > halfWidth)
                    pixels[(texture.height - y - 1) * texture.width + x].a = 0;
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
    }
}
