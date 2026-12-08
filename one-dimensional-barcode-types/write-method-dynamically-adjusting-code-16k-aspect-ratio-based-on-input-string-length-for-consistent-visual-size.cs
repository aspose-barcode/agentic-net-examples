// Title: Dynamic Code 16K Aspect Ratio Adjustment
// Description: Demonstrates computing and applying an appropriate aspect ratio for Code 16K barcodes based on the input string length, keeping the visual size consistent.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on barcode symbology configuration. It showcases the use of BarcodeGenerator, EncodeTypes.Code16K, and barcode parameters such as XDimension and Code16K.AspectRatio. Typical scenarios include generating printable barcodes where data length varies and a uniform appearance is required. Developers often need to adjust aspect ratios dynamically to meet design guidelines.
// Prompt: Write method dynamically adjusting Code 16K aspect ratio based on input string length for consistent visual size.
// Tags: barcode, code16k, aspect ratio, generation, image, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates dynamic adjustment of Code 16K barcode aspect ratio based on input length.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates Code 16K barcodes for sample strings with computed aspect ratios.
    /// </summary>
    static void Main()
    {
        // Create a temporary output directory for the generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "Code16KDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Sample strings of varying lengths to illustrate aspect‑ratio handling.
        List<string> samples = new List<string>
        {
            "A",
            "ABCDEFGHIJ",
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            "12345678901234567890"
        };

        // Process each sample: compute aspect ratio, generate barcode, and report the file path.
        foreach (string text in samples)
        {
            float aspect = ComputeAspectRatio(text);
            string filePath = Path.Combine(outputDir, $"Code16K_{text.Length}_chars.png");
            GenerateCode16KBarcode(text, aspect, filePath);
            Console.WriteLine($"Generated: {filePath}");
        }

        Console.WriteLine("All barcodes generated.");
    }

    /// <summary>
    /// Determines an appropriate aspect ratio for a Code 16K barcode based on the length of the input text.
    /// </summary>
    /// <param name="codeText">The data to encode.</param>
    /// <returns>A float representing the desired aspect ratio.</returns>
    static float ComputeAspectRatio(string codeText)
    {
        int len = codeText.Length;
        if (len <= 10)
            return 20f;
        if (len <= 20)
            return 15f;
        return 10f; // minimum recommended >8
    }

    /// <summary>
    /// Generates a Code 16K barcode image using the specified aspect ratio and saves it to the given path.
    /// </summary>
    /// <param name="codeText">The data to encode.</param>
    /// <param name="aspectRatio">The aspect ratio to apply.</param>
    /// <param name="outputPath">File system path where the PNG image will be saved.</param>
    static void GenerateCode16KBarcode(string codeText, float aspectRatio, string outputPath)
    {
        // Initialize the barcode generator with Code 16K symbology and the provided text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set the X‑dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Apply the computed aspect ratio.
            generator.Parameters.Barcode.Code16K.AspectRatio = aspectRatio;
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}