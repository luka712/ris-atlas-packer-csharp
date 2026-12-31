using System.Runtime.InteropServices;

namespace RisAtlasPacker.Native
{
    /// <summary>
    /// P/Invoke signatures for the ris_atlas_packer C ABI.
    /// </summary>
    internal static class NativeMethods
    {
        private const string DllName = "ris_atlas_packer";

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_atlas_packer_options_init(out NativeOptions options);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern IntPtr ris_atlas_packer_error_string(AtlasPackerError error);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_create(
            in NativeOptions options,
            out IntPtr builder);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_create(
            IntPtr options,
            out IntPtr builder);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_atlas_packer_builder_destroy(IntPtr builder);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_add_png_file(
            AtlasBuilderHandle builder,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string path,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string? spriteName);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_add_directory(
            AtlasBuilderHandle builder,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string path,
            uint recursive);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_set_pivot(
            AtlasBuilderHandle builder,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string spriteName,
            float pivotX,
            float pivotY);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_set_nine_slice(
            AtlasBuilderHandle builder,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string spriteName,
            int left,
            int top,
            int right,
            int bottom);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_pack(
            AtlasBuilderHandle builder,
            out IntPtr atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_builder_matches_file(
            AtlasBuilderHandle builder,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string jsonPath,
            out uint match);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_write(
            AtlasHandle atlas,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string directory,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string bundleName);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_load(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string jsonPath,
            out IntPtr atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ris_atlas_packer_atlas_destroy(IntPtr atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ris_atlas_packer_atlas_page_count(AtlasHandle atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_get_page(
            AtlasHandle atlas,
            int pageIndex,
            out NativePageInfo page);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ris_atlas_packer_atlas_sprite_count(AtlasHandle atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_get_sprite(
            AtlasHandle atlas,
            int spriteIndex,
            out NativeSpriteInfo sprite);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_find_sprite(
            AtlasHandle atlas,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
            out NativeSpriteInfo sprite);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_sprite_uv(
            AtlasHandle atlas,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
            out NativeUv uv);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int ris_atlas_packer_atlas_animation_count(AtlasHandle atlas);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_get_animation(
            AtlasHandle atlas,
            int animationIndex,
            out IntPtr name,
            out int frameCount);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        internal static extern AtlasPackerError ris_atlas_packer_atlas_get_animation_frame(
            AtlasHandle atlas,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string animationName,
            int frameIndex,
            out IntPtr spriteName);
    }
}
