using RisAtlasPacker;

string sprites = Path.Combine(AppContext.BaseDirectory, "sprites");
string output = Path.Combine(AppContext.BaseDirectory, "out");

var options = PackOptions.CreateDefault();
options.MaxWidth = 64;
options.MaxHeight = 64;
options.Padding = 1;

using var builder = new AtlasBuilder(options);
builder.AddDirectory(sprites);

using Atlas atlas = builder.Pack();
atlas.Write(output, "atlas");

Console.WriteLine($"Packed {atlas.SpriteCount} sprite(s) onto {atlas.PageCount} page(s).");
Console.WriteLine($"Wrote {Path.Combine(output, "atlas.json")}");

foreach (AtlasPage page in atlas.Pages)
{
    Console.WriteLine($"  page {page.Name}: {page.Width}x{page.Height} -> {page.Image}");
}

foreach (AtlasSprite sprite in atlas.Sprites)
{
    AtlasUv uv = atlas.GetSpriteUv(sprite.Name);
    Console.WriteLine(
        $"  {sprite.Name}: {sprite.Rect.X},{sprite.Rect.Y} {sprite.Rect.Width}x{sprite.Rect.Height} uv=({uv.U0:0.###},{uv.V0:0.###})-({uv.U1:0.###},{uv.V1:0.###})");
}

using Atlas loaded = Atlas.Load(Path.Combine(output, "atlas.json"));
Console.WriteLine($"Reloaded atlas with {loaded.SpriteCount} sprite(s).");
