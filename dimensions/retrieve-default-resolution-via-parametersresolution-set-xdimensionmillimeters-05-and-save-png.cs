// Title: Generate Code128 barcode with custom X-dimension and default resolution
// Description: Demonstrates retrieving the generator's default resolution, setting the X-dimension to 0.5 mm, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as resolution and X-dimension using the BarcodeGenerator class. Typical use cases include creating high‑quality barcodes for labeling, inventory, and point‑of‑sale systems where precise sizing is required. Developers often need to adjust these settings before rendering the barcode to various image formats.
// Prompt: Retrieve default resolution via Parameters.Resolution, set XDimension.Millimeters 0.5, and save PNG.
// Tags: code128, x-dimension, resolution, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with custom X-dimension and default resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode, adjusts its X-dimension, and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Retrieve the generator's default resolution (dpi) and display it
            float defaultResolution = generator.Parameters.Resolution;
            Console.WriteLine($"Default resolution: {defaultResolution} dpi");

            // Set the X-dimension (module width) to 0.5 millimeters
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}