namespace RisAtlasPacker
{
    /// <summary>
    /// Result code returned by the native atlas packer.
    /// </summary>
    public enum AtlasPackerError
    {
        Success = 0,
        InvalidArgument = 1,
        FileNotFound = 2,
        FileOpenFailed = 3,
        FileReadError = 4,
        FileWriteError = 5,
        UnsupportedFormat = 6,
        ImageTooLarge = 7,
        ParseError = 8,
        OutOfMemory = 9,
        DuplicateName = 10,
        NotFound = 11,
        UnsupportedVersion = 12
    }
}
