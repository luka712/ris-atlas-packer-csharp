using RisAtlasPacker;

namespace RisAtlasPacker.Tests
{
    [TestFixture]
    internal class AtlasPackerTests
    {
        private const string HeroPng = "Data/hero.png";
        private const string GemPng = "Data/gem.png";
        private const string TilePng = "Data/tile.png";
        private const string Walk0Png = "Data/walk_0.png";
        private const string Walk1Png = "Data/walk_1.png";
        private const string ToolkitBundle = "Data/toolkit_bundle.json";

        [Test]
        public void DefaultOptionsMatchNativeLibrary()
        {
            PackOptions options = PackOptions.CreateDefault();
            Assert.That(options.MaxWidth, Is.EqualTo(2048));
            Assert.That(options.MaxHeight, Is.EqualTo(2048));
            Assert.That(options.Padding, Is.EqualTo(1));
            Assert.That(options.SheetName, Is.EqualTo("sprite_sheet"));
            Assert.That(options.PivotX, Is.EqualTo(0.5f));
            Assert.That(options.GroupAnimations, Is.True);
        }

        [Test]
        public void PackPngsWritesPagesAndJsonThenLoadsRoundTrip()
        {
            string output = CreateTempDir("pack_roundtrip");
            try
            {
                var options = new PackOptions
                {
                    MaxWidth = 64,
                    MaxHeight = 64,
                    Padding = 1
                };

                using var builder = new AtlasBuilder(options);
                builder.AddPngFile(HeroPng);
                builder.AddPngFile(GemPng);
                builder.AddPngFile(TilePng);

                using Atlas packed = builder.Pack();
                Assert.That(packed.SpriteCount, Is.EqualTo(3));
                Assert.That(packed.PageCount, Is.EqualTo(1));

                packed.Write(output, "atlas");
                Assert.That(File.Exists(Path.Combine(output, "atlas.json")), Is.True);
                Assert.That(File.Exists(Path.Combine(output, "sprite_sheet_0.png")), Is.True);

                string json = File.ReadAllText(Path.Combine(output, "atlas.json"));
                Assert.That(json, Does.Contain("\"format_version\": 1"));
                Assert.That(json, Does.Contain("\"hero\""));

                using Atlas loaded = Atlas.Load(Path.Combine(output, "atlas.json"));
                Assert.That(loaded.PageCount, Is.EqualTo(packed.PageCount));
                Assert.That(loaded.SpriteCount, Is.EqualTo(packed.SpriteCount));

                foreach (AtlasSprite before in packed.Sprites)
                {
                    AtlasSprite after = loaded.FindSprite(before.Name);
                    Assert.That(after.PageName, Is.EqualTo(before.PageName));
                    Assert.That(after.Rect, Is.EqualTo(before.Rect));
                    Assert.That(after.Rotated, Is.EqualTo(before.Rotated));
                    Assert.That(after.Hash, Is.EqualTo(before.Hash));
                    Assert.That(after.Hash, Has.Length.EqualTo(16));
                }

                AtlasSprite hero = packed.FindSprite("hero");
                Assert.That(hero.Rect.X, Is.GreaterThanOrEqualTo(options.Padding));
                Assert.That(hero.Rect.Y, Is.GreaterThanOrEqualTo(options.Padding));
                Assert.That(hero.Rect.Width, Is.EqualTo(8));
                Assert.That(hero.Rect.Height, Is.EqualTo(6));

                AtlasUv uv = packed.GetSpriteUv("hero");
                AtlasPage page = packed.GetPage(hero.PageIndex);
                Assert.That(uv.U0, Is.EqualTo(hero.Rect.X / (float)page.Width).Within(1e-6));
                Assert.That(uv.V1, Is.EqualTo((hero.Rect.Y + hero.Rect.Height) / (float)page.Height).Within(1e-6));
            }
            finally
            {
                DeleteTempDir(output);
            }
        }

        [Test]
        public void TrimRecordsOriginalSizeAndCropOffset()
        {
            var options = new PackOptions
            {
                MaxWidth = 32,
                MaxHeight = 32,
                Padding = 1,
                Trim = true
            };

            using var builder = new AtlasBuilder(options);
            builder.AddPngFile(GemPng);
            using Atlas atlas = builder.Pack();

            AtlasSprite gem = atlas.FindSprite("gem");
            Assert.That(gem.Trim.Trimmed, Is.True);
            Assert.That(gem.Trim.OriginalWidth, Is.EqualTo(10));
            Assert.That(gem.Trim.OriginalHeight, Is.EqualTo(8));
            Assert.That(gem.Trim.X, Is.EqualTo(2));
            Assert.That(gem.Trim.Y, Is.EqualTo(3));
            Assert.That(gem.Rect.Width, Is.EqualTo(4));
            Assert.That(gem.Rect.Height, Is.EqualTo(2));
        }

        [Test]
        public void DirectoryInputUsesRelativeSpriteNames()
        {
            using var builder = new AtlasBuilder(new PackOptions { MaxWidth = 64, MaxHeight = 64 });
            builder.AddDirectory("Data", recursive: true);
            using Atlas atlas = builder.Pack();

            Assert.That(atlas.TryFindSprite("hero", out AtlasSprite? hero), Is.True);
            Assert.That(hero, Is.Not.Null);
            Assert.That(atlas.TryFindSprite("nested/coin", out AtlasSprite? coin), Is.True);
            Assert.That(coin, Is.Not.Null);
        }

        [Test]
        public void AnimationGroupingCollectsNumberedFrames()
        {
            using var builder = new AtlasBuilder(new PackOptions { MaxWidth = 32, MaxHeight = 32 });
            builder.AddPngFile(Walk0Png);
            builder.AddPngFile(Walk1Png);
            using Atlas atlas = builder.Pack();

            Assert.That(atlas.AnimationCount, Is.EqualTo(1));
            AtlasAnimation walk = atlas.GetAnimation(0);
            Assert.That(walk.Name, Is.EqualTo("walk"));
            Assert.That(walk.Frames, Is.EqualTo(new[] { "walk_0", "walk_1" }));
        }

        [Test]
        public void PivotAndNineSliceAreStoredOnTheSprite()
        {
            using var builder = new AtlasBuilder(new PackOptions { MaxWidth = 32, MaxHeight = 32 });
            builder.AddPngFile(HeroPng);
            builder.SetPivot("hero", 0.25f, 0.75f);
            builder.SetNineSlice("hero", 1, 1, 1, 1);
            using Atlas atlas = builder.Pack();

            AtlasSprite hero = atlas.FindSprite("hero");
            Assert.That(hero.PivotX, Is.EqualTo(0.25f));
            Assert.That(hero.PivotY, Is.EqualTo(0.75f));
            Assert.That(hero.NineSlice.Enabled, Is.True);
            Assert.That(hero.NineSlice.Left, Is.EqualTo(1));
            Assert.That(hero.NineSlice.Bottom, Is.EqualTo(1));
        }

        [Test]
        public void MatchesFileDetectsUnchangedInputs()
        {
            string output = CreateTempDir("matches");
            try
            {
                var options = new PackOptions { MaxWidth = 32, MaxHeight = 32 };
                using var builder = new AtlasBuilder(options);
                builder.AddPngFile(HeroPng);
                using Atlas atlas = builder.Pack();
                atlas.Write(output, "atlas");

                using var same = new AtlasBuilder(options);
                same.AddPngFile(HeroPng);
                Assert.That(same.MatchesFile(Path.Combine(output, "atlas.json")), Is.True);

                using var changed = new AtlasBuilder(options);
                changed.AddPngFile(HeroPng);
                changed.AddPngFile(TilePng);
                Assert.That(changed.MatchesFile(Path.Combine(output, "atlas.json")), Is.False);
            }
            finally
            {
                DeleteTempDir(output);
            }
        }

        [Test]
        public void LoadAcceptsLegacyToolkitBundle()
        {
            using Atlas atlas = Atlas.Load(ToolkitBundle);
            Assert.That(atlas.PageCount, Is.EqualTo(1));
            Assert.That(atlas.SpriteCount, Is.EqualTo(1));

            AtlasSprite hero = atlas.FindSprite("hero");
            Assert.That(hero.Rect.X, Is.EqualTo(1));
            Assert.That(hero.Rect.Y, Is.EqualTo(1));
            Assert.That(hero.Rect.Width, Is.EqualTo(4));
            Assert.That(hero.Rect.Height, Is.EqualTo(4));
            Assert.That(hero.PageName, Is.EqualTo("sprite_sheet_0"));
        }

        [Test]
        public void MissingPngThrowsFileNotFound()
        {
            using var builder = new AtlasBuilder();
            Assert.Throws<FileNotFoundException>(() => builder.AddPngFile("Data/does-not-exist.png"));
        }

        [Test]
        public void DuplicateSpriteNameThrows()
        {
            using var builder = new AtlasBuilder();
            builder.AddPngFile(HeroPng);
            AtlasPackerException ex = Assert.Throws<AtlasPackerException>(() => builder.AddPngFile(HeroPng))!;
            Assert.That(ex.Error, Is.EqualTo(AtlasPackerError.DuplicateName));
        }

        [Test]
        public void MissingSpriteLookupThrowsNotFound()
        {
            using var builder = new AtlasBuilder(new PackOptions { MaxWidth = 32, MaxHeight = 32 });
            builder.AddPngFile(HeroPng);
            using Atlas atlas = builder.Pack();

            AtlasPackerException ex = Assert.Throws<AtlasPackerException>(() => atlas.FindSprite("missing"))!;
            Assert.That(ex.Error, Is.EqualTo(AtlasPackerError.NotFound));
            Assert.That(atlas.TryFindSprite("missing", out _), Is.False);
        }

        [Test]
        public void LoadedAtlasCannotBeWritten()
        {
            using Atlas atlas = Atlas.Load(ToolkitBundle);
            string output = CreateTempDir("loaded_write");
            try
            {
                AtlasPackerException ex = Assert.Throws<AtlasPackerException>(() => atlas.Write(output, "atlas"))!;
                Assert.That(ex.Error, Is.EqualTo(AtlasPackerError.InvalidArgument));
            }
            finally
            {
                DeleteTempDir(output);
            }
        }

        private static string CreateTempDir(string prefix)
        {
            string path = Path.Combine(Path.GetTempPath(), $"ris_atlas_{prefix}_{Guid.NewGuid():N}");
            Directory.CreateDirectory(path);
            return path;
        }

        private static void DeleteTempDir(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
    }
}
