using System.Runtime.InteropServices;
using RisAtlasPacker.Native;

namespace RisAtlasPacker
{
    /// <summary>
    /// Exception thrown when a native atlas packer call fails.
    /// </summary>
    public sealed class AtlasPackerException : Exception
    {
        public AtlasPackerException(AtlasPackerError error, string? detail = null)
            : base(BuildMessage(error, detail))
        {
            Error = error;
        }

        /// <summary>
        /// Native error code.
        /// </summary>
        public AtlasPackerError Error { get; }

        internal static void ThrowIfFailed(AtlasPackerError error, string? path = null)
        {
            if (error == AtlasPackerError.Success)
            {
                return;
            }

            if (error == AtlasPackerError.FileNotFound)
            {
                throw new FileNotFoundException(BuildMessage(error, path), path);
            }

            throw new AtlasPackerException(error, path);
        }

        internal static string ErrorString(AtlasPackerError error)
        {
            NativeResolver.Setup();
            IntPtr ptr = NativeMethods.ris_atlas_packer_error_string(error);
            return Marshal.PtrToStringUTF8(ptr) ?? error.ToString();
        }

        private static string BuildMessage(AtlasPackerError error, string? detail)
        {
            string message = ErrorString(error);
            if (string.IsNullOrEmpty(detail))
            {
                return $"Atlas packer failed: {message} ({error}).";
            }

            return $"Atlas packer failed: {message} ({error}). {detail}";
        }
    }
}
