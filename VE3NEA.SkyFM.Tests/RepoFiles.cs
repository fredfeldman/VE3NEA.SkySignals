using System;
using System.IO;

namespace VE3NEA.SkyFM.Tests
{
  /// <summary>Resolves repo-relative data files (corpus JSON, spike transcripts) for tests.</summary>
  internal static class RepoFiles
  {
    /// <summary>Ascend from the test assembly location to the repo root and resolve
    /// <paramref name="relative"/>.</summary>
    public static string Find(string relative)
      => TryFind(relative) ?? throw new FileNotFoundException(relative);

    /// <summary>Same as <see cref="Find"/>, but returns null when the file is absent — e.g. the
    /// untracked, local-only <c>asr-spike</c> data.</summary>
    public static string? TryFind(string relative)
    {
      for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
      {
        string p = Path.Combine(dir.FullName, relative);
        if (File.Exists(p)) return p;
      }
      return null;
    }
  }
}
