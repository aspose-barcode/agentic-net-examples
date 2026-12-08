// Title: Han Xin barcode generation with in‑memory caching
// Description: Demonstrates generating Han Xin barcodes, caching the image bytes, and saving them to temporary files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use BarcodeGenerator with EncodeTypes.HanXin, configure parameters, and implement a simple in‑memory cache for repeated inputs. Developers often need to generate barcodes repeatedly and want to avoid redundant processing, so caching image bytes improves performance in web or batch scenarios.
// Prompt: Implement caching layer that stores generated Han Xin barcode images keyed by input text.
// Tags: hanxin, barcode, caching, image, generation, aspose.barcode, png

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating Han Xin barcodes, caching them, and saving to temporary files.
/// </summary>
class Program
{
    // Simple in‑memory cache: key = input text, value = PNG image bytes
    private static readonly Dictionary<string, byte[]> _cache = new Dictionary<string, byte[]>();

    /// <summary>
    /// Entry point. Generates barcodes for sample texts, using a cache to avoid duplicate work.
    /// </summary>
    static void Main()
    {
        // Sample texts to generate Han Xin barcodes for
        var samples = new List<string>
        {
            "Sample123",
            "ABC456",
            "汉字测试",
            "https://example.com",
            @"\auto:abc\000009:ΑΒΓΔΕ\auto:abc"
        };

        // Process each sample text
        foreach (var text in samples)
        {
            // Retrieve from cache or generate a new barcode image
            byte[] imageBytes = GetOrCreateBarcode(text);

            // Build a safe file name and write the PNG to a temporary location
            string safeFileName = GetSafeFileName(text) + ".png";
            string outputPath = Path.Combine(Path.GetTempPath(), safeFileName);
            File.WriteAllBytes(outputPath, imageBytes);

            Console.WriteLine($"Barcode for \"{text}\" saved to: {outputPath}");
        }
    }

    /// <summary>
    /// Returns a cached barcode image if available; otherwise generates, caches, and returns a new image.
    /// </summary>
    /// <param name="text">The text to encode in the barcode.</param>
    /// <returns>PNG image bytes representing the barcode.</returns>
    private static byte[] GetOrCreateBarcode(string text)
    {
        // Check cache first
        if (_cache.TryGetValue(text, out var cached))
        {
            Console.WriteLine($"Cache hit for \"{text}\".");
            return cached;
        }

        // Cache miss – generate a new barcode
        Console.WriteLine($"Cache miss for \"{text}\". Generating barcode.");
        byte[] generated = GenerateHanXinBarcode(text);
        _cache[text] = generated; // Store in cache for future use
        return generated;
    }

    /// <summary>
    /// Generates a Han Xin barcode image for the specified text.
    /// </summary>
    /// <param name="text">The text to encode.</param>
    /// <returns>PNG image bytes.</returns>
    private static byte[] GenerateHanXinBarcode(string text)
    {
        // Initialize the generator with Han Xin symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, text))
        {
            // Optional: configure encoding mode, error correction level, and version
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Auto;

            // Save the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray();
            }
        }
    }

    /// <summary>
    /// Creates a file‑system‑safe file name from the input text.
    /// </summary>
    /// <param name="text">Original text.</param>
    /// <returns>Sanitized file name without extension.</returns>
    private static string GetSafeFileName(string text)
    {
        // Replace invalid file name characters with underscores
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            text = text.Replace(c, '_');
        }

        // Truncate if the name is excessively long
        if (text.Length > 50)
        {
            text = text.Substring(0, 50);
        }

        return text;
    }
}