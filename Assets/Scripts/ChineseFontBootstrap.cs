using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Supplies a CJK-capable TMP font for the Windows keyboard/mouse simulator.
/// The project keeps its existing font references; this only fills missing glyphs at runtime.
/// </summary>
public static class ChineseFontBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        var systemFont = Resources.Load<Font>("Fonts/ChineseFallback")
            ?? Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 48);
        if (systemFont == null)
            return;

        var fontAsset = TMP_FontAsset.CreateFontAsset(systemFont, 90, 9,
            GlyphRenderMode.SDFAA, 1024, 1024);
        if (fontAsset == null)
            return;

        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        if (TMP_Settings.fallbackFontAssets != null && !TMP_Settings.fallbackFontAssets.Contains(fontAsset))
            TMP_Settings.fallbackFontAssets.Add(fontAsset);
        SceneManager.sceneLoaded += (_, __) => ApplyToLoadedText(fontAsset);
        ApplyToLoadedText(fontAsset);
    }

    private static void ApplyToLoadedText(TMP_FontAsset fontAsset)
    {
        foreach (var text in Object.FindObjectsOfType<TMP_Text>(true))
        {
            if (!string.IsNullOrEmpty(text.text))
                fontAsset.TryAddCharacters(text.text, out _, true);

            // Keep each object's original font, material, and layout. The generated
            // asset is a fallback only, so existing English glyphs and artwork remain intact.
            if (text.font != null && !text.font.fallbackFontAssetTable.Contains(fontAsset))
                text.font.fallbackFontAssetTable.Add(fontAsset);
        }
    }
}
