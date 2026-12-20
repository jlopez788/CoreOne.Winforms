namespace CoreOne.Winforms.Native;

/// <summary>
/// Specifies DWM frame extension margins (in pixels) for <see cref="WindowsApi.DwmExtendFrameIntoClientArea"/>.
/// </summary>
public struct MARGINS : IEquatable<MARGINS>
{
    public int cxLeftWidth;
    public int cxRightWidth;
    public int cyTopHeight;
    public int cyBottomHeight;

    public MARGINS(int left, int right, int top, int bottom)
    {
        cxLeftWidth = left;
        cxRightWidth = right;
        cyTopHeight = top;
        cyBottomHeight = bottom;
    }

    public static MARGINS None => default;

    public static MARGINS All(int value = -1) => new(value, value, value, value);

    public static MARGINS Left(int width) => new(Math.Max(0, width), 0, 0, 0);

    public static MARGINS Right(int width) => new(0, Math.Max(0, width), 0, 0);

    public static MARGINS Top(int height) => new(0, 0, Math.Max(0, height), 0);

    public static MARGINS Bottom(int height) => new(0, 0, 0, Math.Max(0, height));

    public readonly bool Equals(MARGINS other) =>
        cxLeftWidth == other.cxLeftWidth &&
        cxRightWidth == other.cxRightWidth &&
        cyTopHeight == other.cyTopHeight &&
        cyBottomHeight == other.cyBottomHeight;

    public override readonly bool Equals(object? obj) => obj is MARGINS other && Equals(other);

    public override readonly int GetHashCode() => HashCode.Combine(cxLeftWidth, cxRightWidth, cyTopHeight, cyBottomHeight);

    public static bool operator ==(MARGINS left, MARGINS right) => left.Equals(right);

    public static bool operator !=(MARGINS left, MARGINS right) => !left.Equals(right);
}
