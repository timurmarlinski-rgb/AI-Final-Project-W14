using UnityEditor;
using UnityEngine;

// Import settings for the sliced AI sprites in Resources/Art: single sprite, bottom-centre pivot,
// full-rect mesh (needed for tiled floors and wallpaper), no compression.
public class ArtImporter : AssetPostprocessor
{
    const string Folder = "Assets/Resources/Art/";

    public override uint GetVersion() => 2;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder)) return;
        var ti = (TextureImporter)assetImporter;
        Apply(ti);
    }

    static void Apply(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = true;
        ti.filterMode = FilterMode.Bilinear;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        s.spritePivot = new Vector2(0.5f, 0f);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spritePixelsPerUnit = 100;
        ti.SetTextureSettings(s);
    }

}
