namespace RisAtlasPacker
{
    /// <summary>
    /// Animation assembled from sprites named "&lt;base&gt;_&lt;number&gt;".
    /// </summary>
    public sealed class AtlasAnimation
    {
        internal AtlasAnimation(string name, IReadOnlyList<string> frames)
        {
            Name = name;
            Frames = frames;
        }

        public string Name { get; }

        public IReadOnlyList<string> Frames { get; }
    }
}
