// Title: Caching DataBar Barcode Images for High‑Traffic Web Scenarios
// Description: Demonstrates generating DataBar barcodes and caching the resulting PNG images on disk to avoid redundant processing. Useful for web applications that need to serve barcode images efficiently.
// Category-Description: This example belongs to the Aspose.BarCode image generation and caching category. It shows how to use BarcodeGenerator, set basic barcode parameters, and implement a simple file‑based cache using deterministic hash keys. Developers building high‑traffic services often cache generated barcode images to improve response times and reduce CPU load.
// Prompt: Implement caching for generated DataBar barcode images to improve high‑traffic web performance.
// Tags: databar, barcode, caching, image generation, aspnet, aspose.barcode, png

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating DataBar barcodes and caching the resulting images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample DataBar barcodes, caches them, and outputs the cache locations.
    /// </summary>
    static void Main()
    {
        // Define a set of sample DataBar barcodes to generate or retrieve from cache.
        var samples = new (BaseEncodeType encodeType, string codeText)[]
        {
            (EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"),
            (EncodeTypes.DatabarStackedOmniDirectional, "(01)12345678901231"),
            (EncodeTypes.DatabarExpanded, "(01)12345678901231")
        };

        // Process each sample: obtain a cached image path or generate a new one.
        foreach (var (encodeType, codeText) in samples)
        {
            string imagePath = GetOrCreateBarcodeImage(encodeType, codeText);
            Console.WriteLine($"Barcode image cached at: {imagePath}");
        }
    }

    /// <summary>
    /// Retrieves a cached barcode image if it exists; otherwise generates the barcode, saves it, and returns the file path.
    /// </summary>
    /// <param name="encodeType">The DataBar symbology to use.</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>Full path to the cached or newly created PNG image.</returns>
    private static string GetOrCreateBarcodeImage(BaseEncodeType encodeType, string codeText)
    {
        // Create a deterministic cache folder inside the system temporary directory.
        string cacheFolder = Path.Combine(Path.GetTempPath(), "BarcodeCache");
        Directory.CreateDirectory(cacheFolder);

        // Compute a hash based on the symbology and the encoded text to ensure unique file names.
        string hash = ComputeHash(encodeType.ToString() + "|" + codeText);
        string fileName = $"{encodeType}_{hash}.png";
        string filePath = Path.Combine(cacheFolder, fileName);

        // If the image already exists in the cache, return its path immediately.
        if (File.Exists(filePath))
        {
            return filePath;
        }

        // Otherwise, generate the barcode image using Aspose.BarCode.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set common DataBar parameters: X-dimension and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 30f;
            // For stacked types you might adjust AspectRatio, but defaults are sufficient here.

            // Save the generated barcode as a PNG file in the cache folder.
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        return filePath;
    }

    /// <summary>
    /// Computes a SHA‑256 hash of the provided input string and returns it as a hexadecimal string.
    /// </summary>
    /// <param name="input">The string to hash.</param>
    /// <returns>Hexadecimal representation of the SHA‑256 hash.</returns>
    private static string ComputeHash(string input)
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(bytes);
            var sb = new StringBuilder();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}