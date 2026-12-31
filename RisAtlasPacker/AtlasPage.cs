namespace RisAtlasPacker
{
    /// <summary>
    /// One atlas page.
    /// </summary>
    public sealed class AtlasPage
    {
        internal AtlasPage(
            string name,
            string image,
            int width,
            int height,
            int padding,
            bool premultipliedAlpha,
            ColorSpace colorSpace,
            int spriteCount)
        {
            Name = name;
            Image = image;
            Width = width;
            Height = height;
            Padding = padding;
            PremultipliedAlpha = premultipliedAlpha;
            ColorSpace = colorSpace;
            SpriteCount = spriteCount;
        }

        /// <summary>
        /// Page name, for example "sprite_sheet_0".
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Page image file name, for example "sprite_sheet_0.png".
        /// </summary>
        public string Image { get; }

        public int Width { get; }

        public int Height { get; }

        public int Padding { get; }

        public bool PremultipliedAlpha { get; }

        public ColorSpace ColorSpace { get; }

        public int SpriteCount { get; }
    }
}
