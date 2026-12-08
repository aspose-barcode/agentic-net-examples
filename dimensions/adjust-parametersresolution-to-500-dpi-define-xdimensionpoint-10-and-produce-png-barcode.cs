// Title: Generate high‑resolution Code128 barcode PNG
// Description: Demonstrates creating a Code128 barcode with 500 dpi resolution and a 10‑point X‑dimension, saved as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode image parameters such as resolution and X‑dimension using the BarcodeGenerator class. Typical use cases include producing high‑quality barcodes for printing or digital media. Developers often need to adjust these settings to meet printing standards or visual requirements.
// Prompt: Adjust Parameters.Resolution to 500 dpi, define XDimension.Point 10, and produce PNG barcode.
// Tags: code128, resolution, xdimension, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a high‑resolution Code128 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, sets resolution and X‑dimension, and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set image resolution to 500 dpi
            generator.Parameters.Resolution = 500f;

            // Set X‑dimension (module width) to 10 points
            generator.Parameters.Barcode.XDimension.Point = 10f;

            // Save barcode as PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved file location
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}