namespace RisAtlasPacker
{
    /// <summary>
    /// One packed sprite.
    /// </summary>
    /// <remarks>
    /// Rotation is 90 degrees clockwise. <see cref="Rect"/> is the rectangle occupied on the
    /// page after that rotation, so a trimmed sprite of size W x H is stored as H x W.
    /// To draw the sprite upright, rotate the sampled rectangle 90 degrees counter-clockwise.
    /// </remarks>
    public sealed class AtlasSprite
    {
        internal AtlasSprite(
            string name,
            string pageName,
            int pageIndex,
            AtlasRect rect,
            bool rotated,
            AtlasTrim trim,
            float pivotX,
            float pivotY,
            NineSlice nineSlice,
            string hash)
        {
            Name = name;
            PageName = pageName;
            PageIndex = pageIndex;
            Rect = rect;
            Rotated = rotated;
            Trim = trim;
            PivotX = pivotX;
            PivotY = pivotY;
            NineSlice = nineSlice;
            Hash = hash;
        }

        /// <summary>
        /// Sprite name. For directory inputs this is the relative path with forward slashes and no extension.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Name of the page that contains this sprite.
        /// </summary>
        public string PageName { get; }

        /// <summary>
        /// Index of the page that contains this sprite.
        /// </summary>
        public int PageIndex { get; }

        /// <summary>
        /// Pixel rectangle on the page. Width and height are swapped when <see cref="Rotated"/> is true.
        /// </summary>
        public AtlasRect Rect { get; }

        /// <summary>
        /// True if the sprite was rotated 90 degrees clockwise when packed.
        /// </summary>
        public bool Rotated { get; }

        /// <summary>
        /// Trim info. <see cref="AtlasTrim.Trimmed"/> is false when the source was packed in full.
        /// </summary>
        public AtlasTrim Trim { get; }

        public float PivotX { get; }

        public float PivotY { get; }

        public NineSlice NineSlice { get; }

        /// <summary>
        /// FNV-1a 64-bit hash of the source PNG bytes, as 16 lowercase hex digits.
        /// Empty when the atlas was loaded from a legacy toolkit bundle.
        /// </summary>
        public string Hash { get; }
    }
}
