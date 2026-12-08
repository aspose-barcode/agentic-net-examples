// Title: Generate Code128 barcode and save as SVG
// Description: Demonstrates creating a Code128 barcode with Aspose.BarCode and writing it to an SVG file on disk.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce vector graphics output. Typical use cases include creating printable barcodes for inventory, shipping, or product labeling, where SVG format provides scalability and easy web integration. Developers often need to generate barcodes programmatically and save them in various image formats using the Save method.
// Prompt: Generate a Code128 barcode and save it as an SVG file on disk.
// Tags: code128, barcode generation, svg output, aspose.barcode, encode types, save

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, saves the barcode to SVG, and handles errors.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");

        // Initialize generator with Code128 symbology and data "12345678"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (BarCodeException ex)
            {
                // Handle barcode-specific errors
                Console.WriteLine($"Failed to save SVG barcode: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}