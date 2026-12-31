using System.Runtime.InteropServices;
using RisAtlasPacker.Native;

namespace RisAtlasPacker
{
    /// <summary>
    /// A packed or loaded atlas description.
    /// </summary>
    /// <remarks>
    /// A packed atlas owns page pixels and can be written with <see cref="Write"/>.
    /// An atlas loaded from JSON has no pixel data and cannot be written until it is packed again.
    /// String data returned by queries is copied into managed objects.
    /// </remarks>
    public sealed class Atlas : IDisposable
    {
        private readonly AtlasHandle _handle;
        private bool _disposed;

        internal Atlas(AtlasHandle handle)
        {
            _handle = handle;
        }

        /// <summary>
        /// Read an atlas description JSON file. Page PNG files are not loaded.
        /// Accepts format_version 1 and legacy RisSpriteToolkit bundles.
        /// </summary>
        public static Atlas Load(string jsonPath)
        {
            NativeResolver.Setup();
            ArgumentException.ThrowIfNullOrEmpty(jsonPath);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_load(jsonPath, out IntPtr atlas);
            AtlasPackerException.ThrowIfFailed(error, jsonPath);
            return new Atlas(new AtlasHandle(atlas));
        }

        /// <summary>
        /// Number of pages in the atlas.
        /// </summary>
        public int PageCount
        {
            get
            {
                ThrowIfDisposed();
                return NativeMethods.ris_atlas_packer_atlas_page_count(_handle);
            }
        }

        /// <summary>
        /// Number of sprites in the atlas.
        /// </summary>
        public int SpriteCount
        {
            get
            {
                ThrowIfDisposed();
                return NativeMethods.ris_atlas_packer_atlas_sprite_count(_handle);
            }
        }

        /// <summary>
        /// Number of animations in the atlas.
        /// </summary>
        public int AnimationCount
        {
            get
            {
                ThrowIfDisposed();
                return NativeMethods.ris_atlas_packer_atlas_animation_count(_handle);
            }
        }

        /// <summary>
        /// All pages, in page-index order.
        /// </summary>
        public IReadOnlyList<AtlasPage> Pages
        {
            get
            {
                ThrowIfDisposed();
                int count = PageCount;
                var pages = new AtlasPage[count];
                for (int i = 0; i < count; i++)
                {
                    pages[i] = GetPage(i);
                }
                return pages;
            }
        }

        /// <summary>
        /// All sprites, in sprite-index order.
        /// </summary>
        public IReadOnlyList<AtlasSprite> Sprites
        {
            get
            {
                ThrowIfDisposed();
                int count = SpriteCount;
                var sprites = new AtlasSprite[count];
                for (int i = 0; i < count; i++)
                {
                    sprites[i] = GetSprite(i);
                }
                return sprites;
            }
        }

        /// <summary>
        /// All animations, in animation-index order.
        /// </summary>
        public IReadOnlyList<AtlasAnimation> Animations
        {
            get
            {
                ThrowIfDisposed();
                int count = AnimationCount;
                var animations = new AtlasAnimation[count];
                for (int i = 0; i < count; i++)
                {
                    animations[i] = GetAnimation(i);
                }
                return animations;
            }
        }

        /// <summary>
        /// Write atlas page PNGs and the JSON description into a directory.
        /// Creates the directory when it does not exist.
        /// </summary>
        public void Write(string directory, string bundleName)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(directory);
            ArgumentException.ThrowIfNullOrEmpty(bundleName);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_write(
                _handle, directory, bundleName);
            AtlasPackerException.ThrowIfFailed(error, directory);
        }

        /// <summary>
        /// Read one page.
        /// </summary>
        public AtlasPage GetPage(int pageIndex)
        {
            ThrowIfDisposed();
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_get_page(
                _handle, pageIndex, out NativePageInfo page);
            AtlasPackerException.ThrowIfFailed(error);
            return ToPage(page);
        }

        /// <summary>
        /// Read one sprite by index.
        /// </summary>
        public AtlasSprite GetSprite(int spriteIndex)
        {
            ThrowIfDisposed();
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_get_sprite(
                _handle, spriteIndex, out NativeSpriteInfo sprite);
            AtlasPackerException.ThrowIfFailed(error);
            return ToSprite(sprite);
        }

        /// <summary>
        /// Find a sprite by name.
        /// </summary>
        public AtlasSprite FindSprite(string name)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(name);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_find_sprite(
                _handle, name, out NativeSpriteInfo sprite);
            AtlasPackerException.ThrowIfFailed(error, name);
            return ToSprite(sprite);
        }

        /// <summary>
        /// Find a sprite by name. Returns false when the sprite is missing.
        /// </summary>
        public bool TryFindSprite(string name, out AtlasSprite? sprite)
        {
            ThrowIfDisposed();
            sprite = null;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_find_sprite(
                _handle, name, out NativeSpriteInfo native);
            if (error == AtlasPackerError.NotFound)
            {
                return false;
            }

            AtlasPackerException.ThrowIfFailed(error, name);
            sprite = ToSprite(native);
            return true;
        }

        /// <summary>
        /// Compute texture coordinates for a sprite from its rectangle and page size.
        /// </summary>
        public AtlasUv GetSpriteUv(string name)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(name);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_sprite_uv(
                _handle, name, out NativeUv uv);
            AtlasPackerException.ThrowIfFailed(error, name);
            return new AtlasUv(uv.U0, uv.V0, uv.U1, uv.V1);
        }

        /// <summary>
        /// Read one animation name and its frames.
        /// </summary>
        public AtlasAnimation GetAnimation(int animationIndex)
        {
            ThrowIfDisposed();
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_get_animation(
                _handle, animationIndex, out IntPtr namePtr, out int frameCount);
            AtlasPackerException.ThrowIfFailed(error);

            string name = Marshal.PtrToStringUTF8(namePtr) ?? string.Empty;
            var frames = new string[frameCount];
            for (int i = 0; i < frameCount; i++)
            {
                frames[i] = GetAnimationFrame(name, i);
            }

            return new AtlasAnimation(name, frames);
        }

        /// <summary>
        /// Read one animation frame sprite name.
        /// </summary>
        public string GetAnimationFrame(string animationName, int frameIndex)
        {
            ThrowIfDisposed();
            ArgumentException.ThrowIfNullOrEmpty(animationName);
            AtlasPackerError error = NativeMethods.ris_atlas_packer_atlas_get_animation_frame(
                _handle, animationName, frameIndex, out IntPtr spriteName);
            AtlasPackerException.ThrowIfFailed(error, animationName);
            return Marshal.PtrToStringUTF8(spriteName) ?? string.Empty;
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

        private static AtlasSprite ToSprite(NativeSpriteInfo info)
        {
            return new AtlasSprite(
                Marshal.PtrToStringUTF8(info.Name) ?? string.Empty,
                Marshal.PtrToStringUTF8(info.PageName) ?? string.Empty,
                info.PageIndex,
                new AtlasRect(info.Rect.X, info.Rect.Y, info.Rect.Width, info.Rect.Height),
                info.Rotated != 0,
                new AtlasTrim(
                    info.Trim.Trimmed != 0,
                    info.Trim.X,
                    info.Trim.Y,
                    info.Trim.OriginalWidth,
                    info.Trim.OriginalHeight),
                info.PivotX,
                info.PivotY,
                new NineSlice(
                    info.NineSlice.Enabled != 0,
                    info.NineSlice.Left,
                    info.NineSlice.Top,
                    info.NineSlice.Right,
                    info.NineSlice.Bottom),
                Marshal.PtrToStringUTF8(info.Hash) ?? string.Empty);
        }

        private static AtlasPage ToPage(NativePageInfo info)
        {
            return new AtlasPage(
                Marshal.PtrToStringUTF8(info.Name) ?? string.Empty,
                Marshal.PtrToStringUTF8(info.Image) ?? string.Empty,
                info.Width,
                info.Height,
                info.Padding,
                info.PremultipliedAlpha != 0,
                info.ColorSpace,
                info.SpriteCount);
        }

        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }
    }
}
