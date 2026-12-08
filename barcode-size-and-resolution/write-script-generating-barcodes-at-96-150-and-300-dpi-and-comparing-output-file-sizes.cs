// Title: Generate barcodes at multiple DPI settings and compare file sizes
// Description: Demonstrates how to create Code128 barcodes at 96, 150, and 300 dpi, save them as PNG files, and report the resulting file sizes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce raster images at different resolutions. Developers often need to balance image quality against file size for web or print scenarios, and this snippet illustrates how to programmatically vary DPI and evaluate the impact on output size. Ideal for quick performance or storage assessments in barcode‑related projects.
// Prompt: Write script generating barcodes at 96, 150, and 300 dpi and comparing output file sizes.
// Tags: barcode, code128, dpi, file-size, png, aspose.barcode, generation, resolution

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates Code128 barcodes at several DPI settings, saves them as PNG files,
/// and prints the file sizes for comparison.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, generates barcodes,
    /// and displays size information for each DPI level.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDpiComparison");
        Directory.CreateDirectory(outputDir);

        // DPI values to test.
        int[] resolutions = { 96, 150, 300 };
        // Text to encode in the barcode.
        string codeText = "1234567890";
        // Array to hold file sizes for each generated image.
        var sizes = new long[resolutions.Length];

        // Loop through each DPI setting, generate the barcode, and record its size.
        for (int i = 0; i < resolutions.Length; i++)
        {
            int dpi = resolutions[i];
            // Build the full file path for the current DPI image.
            string filePath = Path.Combine(outputDir, $"barcode_{dpi}dpi.png");

            // Create a barcode generator for Code128 and set the desired resolution.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Parameters.Resolution = dpi;
                // Save the barcode as a PNG file.
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Verify that the file was created and capture its size.
            if (File.Exists(filePath))
            {
                sizes[i] = new FileInfo(filePath).Length;
                Console.WriteLine($"Resolution {dpi} dpi: {sizes[i]} bytes (saved to {filePath})");
            }
            else
            {
                Console.WriteLine($"Failed to generate barcode at {dpi} dpi.");
            }
        }

        // Output a summary table of DPI versus file size.
        Console.WriteLine("\nSize comparison:");
        for (int i = 0; i < resolutions.Length; i++)
        {
            Console.WriteLine($"{resolutions[i]} dpi -> {sizes[i]} bytes");
        }
    }
}