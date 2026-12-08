// Title: Generate Han Xin Barcode and Save as PNG
// Description: Demonstrates creating a Han Xin 2‑D barcode with plain text and saving it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.HanXin. Typical use cases include encoding data for inventory, tracking, or authentication purposes where a compact 2‑D barcode is required. Developers often need to configure encoding mode, error correction, and output format, then persist the image for downstream processing or display.
// Prompt: Generate a Han Xin barcode using EncodeTypes.HanXin with plain text “Sample123” and save PNG.
// Tags: hanxin, barcode, generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinSample.png");

        try
        {
            // Create a BarcodeGenerator for Han Xin symbology with the desired plain text.
            using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
            {
                // Default settings (Auto encode mode, L1 error correction) are sufficient for plain text.
                // Save the generated barcode image as PNG to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}