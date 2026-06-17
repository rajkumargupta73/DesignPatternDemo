// =====================================================================
// FACADE  (Structural)
//
// Intent:   Provide a SIMPLE, unified interface to a complex subsystem.
// Analogy:  Hotel reception. As a guest you don't call each department -
//           you call reception and they coordinate behind the scenes.
// =====================================================================

namespace DesignPatterns.Structural.Facade;

// --- The complex subsystem (5 classes) ---
public class VideoFile
{
    public string Path { get; }
    public VideoFile(string path) { Path = path; }
}

public class AudioMixer
{
    public void Mix(VideoFile v) =>
        Console.WriteLine($"  [Mixer]      mixed audio of {v.Path}");
}

public class VideoConverter
{
    public VideoFile Convert(VideoFile v, string fmt)
    {
        Console.WriteLine($"  [Converter]  -> {fmt}");
        return new VideoFile(System.IO.Path.ChangeExtension(v.Path, fmt));
    }
}

public class Compressor
{
    public VideoFile Compress(VideoFile v, int quality)
    {
        Console.WriteLine($"  [Compressor] quality {quality}");
        return v;
    }
}

public class FileSaver
{
    public void Save(VideoFile v, string path) =>
        Console.WriteLine($"  [Saver]      wrote {path}");
}

// THE FACADE - one method does all the orchestration
public class VideoConverterFacade
{
    public void ConvertToMp4(string inputPath, string outputPath)
    {
        var v = new VideoFile(inputPath);
        new AudioMixer().Mix(v);
        var mp4 = new VideoConverter().Convert(v, "mp4");
        var compressed = new Compressor().Compress(mp4, quality: 8);
        new FileSaver().Save(compressed, outputPath);
    }
}

public static class FacadeDemo
{
    public static void Run()
    {
        // Without a facade, the client would have to know all 5 classes
        // and how to call them in the right order.

        var converter = new VideoConverterFacade();
        converter.ConvertToMp4("/in/movie.avi", "/out/movie.mp4");

        Console.WriteLine();
        Console.WriteLine("Client called ONE method (ConvertToMp4). Behind the scenes:");
        Console.WriteLine("VideoFile -> AudioMixer -> VideoConverter -> Compressor -> FileSaver.");
    }
}
