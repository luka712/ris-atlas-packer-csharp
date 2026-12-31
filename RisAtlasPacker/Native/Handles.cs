using System.Runtime.InteropServices;

namespace RisAtlasPacker.Native
{
    internal sealed class AtlasBuilderHandle : SafeHandle
    {
        public AtlasBuilderHandle() : base(IntPtr.Zero, ownsHandle: true)
        {
        }

        public AtlasBuilderHandle(IntPtr handle) : this()
        {
            SetHandle(handle);
        }

        public override bool IsInvalid => handle == IntPtr.Zero;

        protected override bool ReleaseHandle()
        {
            NativeMethods.ris_atlas_packer_builder_destroy(handle);
            return true;
        }
    }

    internal sealed class AtlasHandle : SafeHandle
    {
        public AtlasHandle() : base(IntPtr.Zero, ownsHandle: true)
        {
        }

        public AtlasHandle(IntPtr handle) : this()
        {
            SetHandle(handle);
        }

        public override bool IsInvalid => handle == IntPtr.Zero;

        protected override bool ReleaseHandle()
        {
            NativeMethods.ris_atlas_packer_atlas_destroy(handle);
            return true;
        }
    }
}
