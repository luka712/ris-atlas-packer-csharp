using System.Runtime.InteropServices;

namespace RisAtlasPacker.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeOptions
    {
        public int MaxWidth;
        public int MaxHeight;
        public int Padding;
        public uint PowerOfTwo;
        public uint Trim;
        public uint AllowRotation;
        public IntPtr SheetName;
        public float PivotX;
        public float PivotY;
        public uint PremultiplyAlpha;
        public ColorSpace ColorSpace;
        public uint GroupAnimations;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeRect
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeTrim
    {
        public uint Trimmed;
        public int X;
        public int Y;
        public int OriginalWidth;
        public int OriginalHeight;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeNineSlice
    {
        public uint Enabled;
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeUv
    {
        public float U0;
        public float V0;
        public float U1;
        public float V1;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeSpriteInfo
    {
        public IntPtr Name;
        public IntPtr PageName;
        public int PageIndex;
        public NativeRect Rect;
        public uint Rotated;
        public NativeTrim Trim;
        public float PivotX;
        public float PivotY;
        public NativeNineSlice NineSlice;
        public IntPtr Hash;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativePageInfo
    {
        public IntPtr Name;
        public IntPtr Image;
        public int Width;
        public int Height;
        public int Padding;
        public uint PremultipliedAlpha;
        public ColorSpace ColorSpace;
        public int SpriteCount;
    }
}
