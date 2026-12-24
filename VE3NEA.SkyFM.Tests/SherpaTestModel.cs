using System.IO;
using System.Runtime.CompilerServices;

namespace VE3NEA.SkyFM.Tests
{
  /// <summary>Points the promoted <see cref="SherpaOnnxEngine.ModelDirectory"/> (integration plan A1)
  /// at the repo model dir once for the whole test assembly, so the harness call sites keep using the
  /// bare <c>SherpaOnnxEngine.Hotwords()</c> factories. Production instead sets the property to the
  /// downloaded model-pack folder. The model is local only (not in git): when it is absent the directory
  /// stays empty, so model-free tests still run and anything that loads the engine fails with its own
  /// "ModelDirectory is not set" message.</summary>
  internal static class SherpaTestModel
  {
    public static readonly string Dir = Path.GetDirectoryName(RepoFiles.TryFind(
      Path.Combine("asr-spike", "sherpa", "sherpa-onnx-zipformer-gigaspeech-2023-12-12", "tokens.txt"))) ?? "";

    [ModuleInitializer]
    internal static void Init() => SherpaOnnxEngine.ModelDirectory = Dir;
  }
}
