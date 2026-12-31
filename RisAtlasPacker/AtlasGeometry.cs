namespace RisAtlasPacker
{
    /// <summary>
    /// Axis-aligned rectangle in pixels. Origin is the top-left of the atlas page.
    /// </summary>
    public readonly record struct AtlasRect(int X, int Y, int Width, int Height);

    /// <summary>
    /// Trim rectangle inside the original source image.
    /// </summary>
    public readonly record struct AtlasTrim(
        bool Trimmed,
        int X,
        int Y,
        int OriginalWidth,
        int OriginalHeight);

    /// <summary>
    /// Nine-slice borders in pixels, measured on the unrotated trimmed sprite.
    /// </summary>
    public readonly record struct NineSlice(
        bool Enabled,
        int Left,
        int Top,
        int Right,
        int Bottom);

    /// <summary>
    /// Texture coordinates of a sprite rectangle on its page.
    /// </summary>
    public readonly record struct AtlasUv(float U0, float V0, float U1, float V1);
}
