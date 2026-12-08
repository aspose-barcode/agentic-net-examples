// Title: Generate a Code16K barcode with custom aspect ratio and save as PNG
// Description: Demonstrates creating a Code16K barcode, setting its AspectRatio to 11, and exporting the image to a timestamped PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode parameters such as XDimension and AspectRatio using the BarcodeGenerator class. Typical use cases include generating high‑density barcodes for inventory or tracking systems where precise visual dimensions are required. Developers often need to customize symbology settings and export the result in common image formats like PNG.
// Prompt: Produce a Code16K barcode, set AspectRatio to 11, then export the image using string interpolation for file name.
// Tags: code16k, barcode generation, png export, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code16K barcode, adjusts its aspect ratio,
/// and saves the result as a PNG image with a timestamped filename.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the barcode.
        string codeText = "Aspose.Barcode";

        // Build an output file path that includes a timestamp using string interpolation.
        string outputFile = Path.Combine(
            Directory.GetCurrentDirectory(),
            $"Code16K_AspectRatio11_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        // Initialize the barcode generator for Code16K symbology with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the aspect ratio of the Code16K barcode to 11.
            generator.Parameters.Barcode.Code16K.AspectRatio = 11f;

            // Save the generated barcode image to the specified PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}