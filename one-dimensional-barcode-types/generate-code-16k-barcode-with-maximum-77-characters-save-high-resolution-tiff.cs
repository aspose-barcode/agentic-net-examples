// Title: Generate a Code 16K barcode and save as high‑resolution TIFF
// Description: Demonstrates creating a Code 16K barcode with the maximum allowed 77 characters and exporting it as a high‑resolution TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code16K. Typical use cases include encoding large data strings for inventory, shipping, or document tracking where high‑resolution raster output is required. Developers often need to adjust resolution, module size, and aspect ratio to meet printing standards, and this snippet illustrates those common settings.
// Prompt: Generate Code 16K barcode with maximum 77 characters, save high‑resolution TIFF.
// Tags: code16k, barcode, generation, tiff, highresolution, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code 16K barcode with up to 77 characters
/// and saves it as a high‑resolution TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "Code16KExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Sample code text containing the maximum of 77 characters allowed for Code 16K.
        string codeText = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789abcdefghijklmnopqrstuvwxyz0123456789ABCD";

        // Truncate the text if it somehow exceeds the 77‑character limit.
        if (codeText.Length > 77)
        {
            codeText = codeText.Substring(0, 77);
        }

        // Full path for the resulting TIFF file.
        string outputPath = Path.Combine(outputDir, "Code16K.tiff");

        // Initialize the barcode generator with the Code 16K symbology and the prepared text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set a high resolution (e.g., 300 DPI) for better print quality.
            generator.Parameters.Resolution = 300f;

            // Define the module (X‑dimension) width in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Increase the aspect ratio to ensure sufficient height for the barcode.
            generator.Parameters.Barcode.Code16K.AspectRatio = 10f;

            // Save the barcode as a high‑resolution TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Code 16K barcode saved to: {outputPath}");
    }
}