using Xunit;

namespace VE3NEA.SkyFM.Tests
{
  /// <summary>A fact that needs a local-only data file: runs when the file is present, otherwise is
  /// reported as skipped with the missing path.</summary>
  internal sealed class RepoFileFactAttribute : FactAttribute
  {
    public RepoFileFactAttribute(string relative)
    {
      if (RepoFiles.TryFind(relative) == null) Skip = $"local-only data file not found: {relative}";
    }
  }
}
