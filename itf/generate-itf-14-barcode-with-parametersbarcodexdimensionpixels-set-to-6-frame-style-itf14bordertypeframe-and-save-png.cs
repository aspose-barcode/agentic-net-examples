// Title: Generate ITF-14 barcode with custom X-dimension and frame border
// Description: Demonstrates creating an ITF‑14 barcode, setting the X‑dimension to 6 pixels, applying a frame border, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension and border style using the BarcodeGenerator class. Typical use cases include creating product packaging barcodes (e.g., ITF‑14) with specific visual requirements. Developers often need to adjust size, border, and output format when integrating barcode creation into automated workflows.
// Prompt: Generate ITF‑14 barcode with Parameters.Barcode.XDimension.Pixels set to 6, frame style ITF14BorderType.Frame, and save PNG.
// Tags: itf14, barcode, generation, xdimension, border, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with custom X‑dimension and frame border, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "ITF14.png");

        // Initialize the barcode generator with ITF‑14 symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X‑dimension (module width) to 6 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 6;

            // Apply a frame border around the ITF‑14 barcode
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"ITF-14 barcode saved to: {outputPath}");
    }
}