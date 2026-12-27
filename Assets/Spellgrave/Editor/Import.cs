using UnityEditor;
using UnityEngine;

namespace Spellgrave.EditorTools
{
    public class Import : AssetPostprocessor
    {
        public override uint GetVersion() => 3; // one more whenever the rules below change
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/Spellgrave/")) return; var t = (TextureImporter)assetImporter; t.textureCompression = TextureImporterCompression.Uncompressed; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp;
            bool icon = assetPath.Contains("/Icons/"); t.mipmapEnabled = icon; if (icon) { t.npotScale = TextureImporterNPOTScale.ToLarger; /* only powers of two can be compressed with mip levels */ t.alphaIsTransparency = true; t.filterMode = FilterMode.Trilinear; if (assetPath.Contains("/gt_")) t.textureCompression = TextureImporterCompression.CompressedHQ; }
            if (icon && !assetPath.EndsWith("app.png")) { t.textureCompression = TextureImporterCompression.Compressed; t.crunchedCompression = true; t.compressionQuality = 90; /* a small download on Windows */ var an = t.GetPlatformTextureSettings("Android"); an.overridden = true; an.maxTextureSize = 256; an.format = assetPath.Contains("/gt_") ? TextureImporterFormat.ASTC_8x8 : TextureImporterFormat.ASTC_6x6; t.SetPlatformTextureSettings(an); } // phones: a quarter of the memory
            if (assetPath.EndsWith("atlas.png") || assetPath.EndsWith("demon.png")) t.filterMode = FilterMode.Point; // tiny colour cells: no bleeding
        }
        void OnPreprocessAudio()
        {
            var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; bool music = assetPath.Contains("music_"); s.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; bool voice = assetPath.Contains("/Voice/"); s.quality = voice ? .34f : .7f; a.defaultSampleSettings = s; if (!music) a.forceToMono = true;
        }
    }
}
