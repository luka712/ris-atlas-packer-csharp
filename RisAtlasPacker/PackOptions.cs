using System.Runtime.InteropServices;
using RisAtlasPacker.Native;

namespace RisAtlasPacker
{
    /// <summary>
    /// Packing options. Defaults match the native library.
    /// </summary>
    public sealed class PackOptions
    {
        /// <summary>
        /// Maximum page width in pixels. Default 2048. Must be in [1, 16384].
        /// </summary>
        public int MaxWidth { get; set; } = 2048;

        /// <summary>
        /// Maximum page height in pixels. Default 2048. Must be in [1, 16384].
        /// </summary>
        public int MaxHeight { get; set; } = 2048;

        /// <summary>
        /// Padding in pixels around every sprite and the page edge. Default 1.
        /// The gap between two neighbouring sprites is twice this value.
        /// </summary>
        public int Padding { get; set; } = 1;

        /// <summary>
        /// When true, each page is shrunk to the smallest power-of-two size that still
        /// contains the packed sprites, and <see cref="MaxWidth"/> / <see cref="MaxHeight"/>
        /// must themselves be powers of two. Default false.
        /// </summary>
        public bool PowerOfTwo { get; set; }

        /// <summary>
        /// When true, fully transparent border pixels are cropped before packing. Default false.
        /// </summary>
        public bool Trim { get; set; }

        /// <summary>
        /// When true, a sprite may be rotated 90 degrees clockwise. Default false.
        /// </summary>
        public bool AllowRotation { get; set; }

        /// <summary>
        /// Base name of the atlas pages. Page i is named "&lt;SheetName&gt;_i". Default "sprite_sheet".
        /// </summary>
        public string SheetName { get; set; } = "sprite_sheet";

        /// <summary>
        /// Default pivot X in 0..1. Default 0.5.
        /// </summary>
        public float PivotX { get; set; } = 0.5f;

        /// <summary>
        /// Default pivot Y in 0..1. Default 0.5.
        /// </summary>
        public float PivotY { get; set; } = 0.5f;

        /// <summary>
        /// When true, page pixels are stored premultiplied by alpha. Default false.
        /// </summary>
        public bool PremultiplyAlpha { get; set; }

        /// <summary>
        /// Page color-space metadata. Default sRGB.
        /// </summary>
        public ColorSpace ColorSpace { get; set; } = ColorSpace.Srgb;

        /// <summary>
        /// When true, group sprites named "&lt;base&gt;_&lt;number&gt;" into animations. Default true.
        /// </summary>
        public bool GroupAnimations { get; set; } = true;

        /// <summary>
        /// Fill a new instance with the native library defaults.
        /// </summary>
        public static PackOptions CreateDefault()
        {
            NativeResolver.Setup();
            NativeMethods.ris_atlas_packer_options_init(out NativeOptions native);
            return FromNative(native);
        }

        internal NativeOptions ToNative(out IntPtr sheetNamePtr)
        {
            sheetNamePtr = IntPtr.Zero;
            if (!string.IsNullOrEmpty(SheetName))
            {
                sheetNamePtr = Marshal.StringToCoTaskMemUTF8(SheetName);
            }

            return new NativeOptions
            {
                MaxWidth = MaxWidth,
                MaxHeight = MaxHeight,
                Padding = Padding,
                PowerOfTwo = PowerOfTwo ? 1u : 0u,
                Trim = Trim ? 1u : 0u,
                AllowRotation = AllowRotation ? 1u : 0u,
                SheetName = sheetNamePtr,
                PivotX = PivotX,
                PivotY = PivotY,
                PremultiplyAlpha = PremultiplyAlpha ? 1u : 0u,
                ColorSpace = ColorSpace,
                GroupAnimations = GroupAnimations ? 1u : 0u
            };
        }

        private static PackOptions FromNative(NativeOptions native)
        {
            return new PackOptions
            {
                MaxWidth = native.MaxWidth,
                MaxHeight = native.MaxHeight,
                Padding = native.Padding,
                PowerOfTwo = native.PowerOfTwo != 0,
                Trim = native.Trim != 0,
                AllowRotation = native.AllowRotation != 0,
                SheetName = native.SheetName == IntPtr.Zero
                    ? "sprite_sheet"
                    : Marshal.PtrToStringUTF8(native.SheetName) ?? "sprite_sheet",
                PivotX = native.PivotX,
                PivotY = native.PivotY,
                PremultiplyAlpha = native.PremultiplyAlpha != 0,
                ColorSpace = native.ColorSpace,
                GroupAnimations = native.GroupAnimations != 0
            };
        }
    }
}
