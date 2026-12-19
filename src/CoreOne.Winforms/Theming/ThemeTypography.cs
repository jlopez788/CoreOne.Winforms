namespace CoreOne.Winforms.Theming;

/// <summary>
/// Font size scale for body, label, and heading text.
/// </summary>
public sealed record ThemeFontScale(float BodySize = 9.5f, float LabelSize = 8.75f, float HeadingSize = 10.5f);

/// <summary>
/// Typography configuration with safe font family fallback and cached GDI Font instances.
/// </summary>
public sealed class ThemeTypography : Disposable
{
    private readonly Lock Sync = new();
    private readonly Dictionary<(float Size, FontStyle Style), Font> FontCache = [];
    private readonly FontFamily ResolvedFamily;

    public string FontFamilyName => ResolvedFamily.Name;
    public ThemeFontScale Scale { get; }

    public Font Body => GetFont(Scale.BodySize, FontStyle.Regular);
    public Font Label => GetFont(Scale.LabelSize, FontStyle.Regular);
    public Font SemiBold => GetFont(Scale.BodySize, FontStyle.Bold);
    public Font Heading => GetFont(Scale.HeadingSize, FontStyle.Bold);

    public ThemeTypography(string? preferredFamily = null, ThemeFontScale? scale = null)
    {
        Scale = scale ?? new ThemeFontScale();
        ResolvedFamily = ResolveFontFamily(preferredFamily, "Segoe UI");
    }

    /// <summary>
    /// Returns a cached Font instance for the requested size and style.
    /// </summary>
    public Font GetFont(float size, FontStyle style = FontStyle.Regular)
    {
        lock (Sync)
        {
            var key = (size, style);
            if (!FontCache.TryGetValue(key, out var font))
            {
                font = new Font(ResolvedFamily, size, style);
                FontCache[key] = font;
            }
            return font;
        }
    }

    protected override void OnDispose()
    {
        lock (Sync)
        {
            foreach (var font in FontCache.Values)
            {
                font.Dispose();
            }
            FontCache.Clear();
        }
        base.OnDispose();
    }

    private static FontFamily ResolveFontFamily(params string?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
                continue;

            var match = FontFamily.Families.FirstOrDefault(f =>
                string.Equals(f.Name, candidate, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                return match;
        }

        return SystemFonts.DefaultFont.FontFamily;
    }
}
