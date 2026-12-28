// Ethan constraint (2026-12-28): visuals razor sharp, no crash on iPhone 7 Plus.
// NEVER downscale textures/sprites. Crash prevention = Addressables unload
// discipline, async loading, memory budget, pooling -- never blur/downscale.
// This postprocessor enforces native-resolution ASTC 4x4 (highest quality)
// import settings for iPhone on every texture (re)import.
using UnityEditor;
using UnityEngine;

public class IOSImportGuard : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        var importer = (TextureImporter)assetImporter;

        // Native max size: never below source. 16384 = Unity cap; A10 supports it.
        // (Per-texture .meta already carries exact native pow2 max; this guards
        //  newly added textures whose meta still has the 2048 default.)
        if (importer.maxTextureSize < 8192)
            importer.maxTextureSize = 16384;

        // Mipmaps for world/default/normal textures. Sprite atlases keep their
        // original setting to avoid atlas bleeding at 1:1 UI scale.
        if (importer.textureType != TextureImporterType.Sprite)
            importer.mipmapEnabled = true;

        var ios = importer.GetPlatformTextureSettings("iPhone");
        ios.overridden = true;
        ios.format = TextureImporterFormat.ASTC_4x4; // highest-quality ASTC
        ios.compressionQuality = 100;
        ios.textureCompression = TextureImporterCompression.CompressedHQ;
        if (ios.maxTextureSize < 8192)
            ios.maxTextureSize = 16384;
        importer.SetPlatformTextureSettings(ios);
    }
}
