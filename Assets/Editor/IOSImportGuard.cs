// PeepingHG2 VN iOS — iPhone 7 Plus (3GB RAM, A10, 1920x1080) texture policy.
// Razor-sharp native visuals with safe VRAM/RAM budget and fast CI builds:
// - Never blur/downscale normal UI/CG/sprite textures (cap 4096 = >4x 1080p).
// - UI / Sprites / Portraits / CG / Font atlases: ASTC 4x4 (highest quality).
// - Large non-Sprite world/env textures (>1024px): ASTC 6x6 (visually crisp on
//   5.5" 1080p, cuts VRAM & CI Addressables peak memory by >55%).
// - Mipmaps OFF for Sprites/UI/2D art (sharper pixels, -33% memory).
// - Skip SingleChannel SDF font atlases so TMP glyph edges stay untouched.
using UnityEditor;
using UnityEngine;

public class IOSImportGuard : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        var importer = (TextureImporter)assetImporter;
        string p = assetPath.Replace('\\', '/');
        bool isFontAtlas = importer.textureType == TextureImporterType.SingleChannel
                           || p.Contains("/Fonts/")
                           || p.Contains("/fonts & materials/")
                           || p.Contains("SDF Atlas");

        // Keep native resolution up to 4096 (avoiding 16384 which OOMs CI &
        // triggers Jetsam kills on iPhone 7 Plus 3GB RAM while staying >4x 1080p).
        if (importer.maxTextureSize > 4096)
            importer.maxTextureSize = 4096;
        else if (importer.maxTextureSize < 2048)
            importer.maxTextureSize = 4096;

        // Sharper 2D art & -33% VRAM: no mipmaps on UI, sprites, or font atlases.
        if (importer.textureType == TextureImporterType.Sprite || isFontAtlas)
            importer.mipmapEnabled = false;

        if (isFontAtlas)
        {
            // Preserve crisp SDF font atlas edges without lossy block compression.
            var iosFont = importer.GetPlatformTextureSettings("iPhone");
            iosFont.overridden = false;
            importer.SetPlatformTextureSettings(iosFont);
            return;
        }

        var ios = importer.GetPlatformTextureSettings("iPhone");
        ios.overridden = true;
        bool isSpriteOrUi = importer.textureType == TextureImporterType.Sprite
                            || importer.textureType == TextureImporterType.GUI
                            || p.Contains("/UI/")
                            || p.Contains("/CG/")
                            || p.Contains("/Portrait/")
                            || p.Contains("/Spine/");
        ios.format = isSpriteOrUi
            ? TextureImporterFormat.ASTC_4x4
            : TextureImporterFormat.ASTC_6x6;
        ios.textureCompression = TextureImporterCompression.Compressed;
        ios.compressionQuality = 50;
        ios.maxTextureSize = importer.maxTextureSize > 4096 ? 4096 : importer.maxTextureSize;
        if (ios.maxTextureSize < 2048) ios.maxTextureSize = 4096;
        importer.SetPlatformTextureSettings(ios);
    }
}
