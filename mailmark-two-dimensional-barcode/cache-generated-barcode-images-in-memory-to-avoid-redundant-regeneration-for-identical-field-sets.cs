// Title: Barcode Image Caching Example
// Description: Demonstrates caching of generated barcode images in memory to avoid redundant regeneration for identical parameters.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator together with a simple in‑memory dictionary cache. This example belongs to the barcode generation and optimization category, illustrating typical use cases where developers need to generate barcodes repeatedly with the same data and want to improve performance by reusing previously generated images. Key API classes include BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Cache generated barcode images in memory to avoid redundant regeneration for identical field sets.
// Tags: barcode, caching, code128, png, aspose.barcode, generation, memory cache, encode types

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a simple demonstration of in‑memory caching for barcode images generated with Aspose.BarCode.
/// </summary>
class Program
{
    // In‑memory cache: key = "symbology|codeText", value = PNG byte array
    private static readonly Dictionary<string, byte[]> _cache = new Dictionary<string, byte[]>();

    /// <summary>
    /// Entry point of the example. Generates barcodes, writes them to files, and shows cache hits/misses.
    /// </summary>
    static void Main()
    {
        // Define a sample symbology and code text
        string symbology = "Code128";
        string codeText = "12345";

        // First request – generates the barcode and stores it in the cache
        byte[] image1 = GetBarcodeImage(symbology, codeText);
        File.WriteAllBytes("barcode1.png", image1);
        Console.WriteLine("Generated barcode1.png");

        // Second request with identical fields – should retrieve the image from the cache
        byte[] image2 = GetBarcodeImage(symbology, codeText);
        File.WriteAllBytes("barcode2.png", image2);
        Console.WriteLine("Retrieved cached barcode2.png");

        // Different code text – forces generation of a new barcode
        string codeText2 = "ABCDE";
        byte[] image3 = GetBarcodeImage(symbology, codeText2);
        File.WriteAllBytes("barcode3.png", image3);
        Console.WriteLine("Generated barcode3.png");
    }

    /// <summary>
    /// Retrieves a barcode image from the cache or generates a new one if not present.
    /// </summary>
    /// <param name="symbologyName">The name of the barcode symbology (e.g., "Code128").</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>PNG image data as a byte array.</returns>
    private static byte[] GetBarcodeImage(string symbologyName, string codeText)
    {
        // Build a unique cache key from the input parameters
        string key = symbologyName + "|" + codeText;

        // Return cached data if it exists
        if (_cache.TryGetValue(key, out var cachedData))
        {
            Console.WriteLine("Cache hit for key: " + key);
            return cachedData;
        }

        // Resolve the EncodeTypes enum value from the symbology name
        BaseEncodeType encodeType = ResolveEncodeType(symbologyName);

        // Generate a new barcode image
        byte[] imageData = GenerateBarcode(encodeType, codeText);

        // Store the newly generated image in the cache
        _cache[key] = imageData;
        Console.WriteLine("Cache miss - generated new barcode for key: " + key);
        return imageData;
    }

    /// <summary>
    /// Maps a symbology name to the corresponding <see cref="BaseEncodeType"/> value using reflection.
    /// </summary>
    /// <param name="symbologyName">The name of the symbology.</param>
    /// <returns>The matching <see cref="BaseEncodeType"/>.</returns>
    /// <exception cref="ArgumentException">Thrown when the symbology name is not found.</exception>
    private static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        // Look up the static field in EncodeTypes that matches the provided name
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            throw new ArgumentException($"Unknown symbology: {symbologyName}");
        }
        return (BaseEncodeType)field.GetValue(null);
    }

    /// <summary>
    /// Generates a PNG barcode image using the specified encode type and text.
    /// </summary>
    /// <param name="encodeType">The barcode symbology type.</param>
    /// <param name="codeText">The text to encode.</param>
    /// <returns>PNG image data as a byte array.</returns>
    private static byte[] GenerateBarcode(BaseEncodeType encodeType, string codeText)
    {
        // Create a BarcodeGenerator, render to a memory stream, and return the byte array
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}