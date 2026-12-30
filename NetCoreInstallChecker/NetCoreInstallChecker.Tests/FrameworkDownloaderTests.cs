using System;
using System.Threading.Tasks;
using NetCoreInstallChecker.Structs.Config.Enum;
using NuGet.Versioning;
using Xunit;
using Xunit.Abstractions;

namespace NetCoreInstallChecker.Tests
{
    public class FrameworkDownloaderTests
    {
        private readonly ITestOutputHelper _output;
        public FrameworkDownloaderTests(ITestOutputHelper testOutputHelper) => _output = testOutputHelper;

        [Fact]
        public async Task GetDownloadUrls()
        {
            // Get all download URLs
            var downloader = new FrameworkDownloader(new NuGetVersion("5.0.0"), FrameworkName.App);
            foreach (var platform in Enum.GetValues<Platform>())
            {
                foreach (var arch in Enum.GetValues<Architecture>())
                {
                    foreach (var format in Enum.GetValues<Format>())
                    {
                        var label = $"Download URL ({platform}, {arch}, {format}): ";
                        if (format == Format.Executable && (platform == Platform.Linux || platform == Platform.LinuxMusl))
                        {
                            await Assert.ThrowsAsync<NotSupportedException>(() =>
                                downloader.GetDownloadUrlAsync(arch, platform, format, tryGetLatestPatch: false));
                            continue;
                        }

                        var url = await downloader.GetDownloadUrlAsync(arch, platform, format, tryGetLatestPatch: false);
                        Assert.StartsWith("https://builds.dotnet.microsoft.com/dotnet/Runtime/5.0.0/", url);
                        _output.WriteLine(label + url);
                    }
                }
            }
        }
    }
}
