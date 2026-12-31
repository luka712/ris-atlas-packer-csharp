using System.Runtime.InteropServices;
using RisAtlasPacker.Native;

namespace RisAtlasPacker
{
    /// <summary>
    /// Collects PNG sprites and packs them into an <see cref="Atlas"/>.
    /// </summary>
    public sealed class AtlasBuilder : IDisposable
    {
        private readonly AtlasBuilderHandle _handle;
        private bool _disposed;

        /// <summary>
        /// Create a builder with the given packing options, or the native defaults when
        /// <paramref name="options"/> is null.
        /// </summary>
        public AtlasBuilder(PackOptions? options = null)
        {
            NativeResolver.Setup();

            AtlasPackerError error;
            IntPtr nativeBuilder;
            IntPtr sheetNamePtr = IntPtr.Zero;
            try
            {
                if (options is null)
                {
                    error = NativeMethods.ris_atlas_packer_builder_create(IntPtr.Zero, out nativeBuilder);
                }
                else
                {
                    NativeOptions native = options.ToNative(out sheetNamePtr);
                    error = NativeMethods.ris_atlas_packer_builder_create(in native, out nativeBuilder);
                }
            }
            finally
            {
                if (sheetNamePtr != IntPtr.Zero)
                {
                    Marshal.FreeCoTaskMem(sheetNamePtr);
                }
            }

            AtlasPackerException.ThrowIfFailed(error);
            _handle = new AtlasBuilderHandle(nativeBuilder);
        }

        /// <summary>
        /// Load a PNG file and add it to the builder.
        /// The sprite name is the file name without its extension, unless
        /// <paramref name="spriteName"/> is set.
        /// </summary>
        public void AddPngFile(string path, string? spriteName = null)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(path);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_add_png_file(
                _handle, path, spriteName);
            AtlasPackerException.ThrowIfFailed(error, path);
        }

        /// <summary>
        /// Add every .png file in a directory. Sprite names are paths relative to
        /// <paramref name="path"/>, with forward slashes and without the extension.
        /// </summary>
        public void AddDirectory(string path, bool recursive = false)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(path);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_add_directory(
                _handle, path, recursive ? 1u : 0u);
            AtlasPackerException.ThrowIfFailed(error, path);
        }

        /// <summary>
        /// Set the pivot of a sprite that has already been added. Pivot values are in 0..1.
        /// </summary>
        public void SetPivot(string spriteName, float pivotX, float pivotY)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(spriteName);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_set_pivot(
                _handle, spriteName, pivotX, pivotY);
            AtlasPackerException.ThrowIfFailed(error, spriteName);
        }

        /// <summary>
        /// Set nine-slice borders of a sprite that has already been added.
        /// Borders are pixels on the unrotated trimmed sprite.
        /// </summary>
        public void SetNineSlice(string spriteName, int left, int top, int right, int bottom)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(spriteName);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_set_nine_slice(
                _handle, spriteName, left, top, right, bottom);
            AtlasPackerException.ThrowIfFailed(error, spriteName);
        }

        /// <summary>
        /// Return true when an existing description matches the builder inputs and packing options.
        /// Used to skip a rebuild.
        /// </summary>
        public bool MatchesFile(string jsonPath)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(jsonPath);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_matches_file(
                _handle, jsonPath, out uint match);
            AtlasPackerException.ThrowIfFailed(error, jsonPath);
            return match != 0;
        }

        /// <summary>
        /// Pack every added sprite and render the atlas pages in memory.
        /// </summary>
        public Atlas Pack()
        {
            ThrowIfDisposed();
            AtlasPackerError error = NativeMethods.ris_atlas_packer_builder_pack(_handle, out IntPtr atlas);
            AtlasPackerException.ThrowIfFailed(error);
            return new Atlas(new AtlasHandle(atlas));
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _handle.Dispose();
            _disposed = true;
        }

        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }
    }
}
