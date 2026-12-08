// Title: Generate PNG barcode with custom XDimension in pixels
// Description: Demonstrates creating a Code128 barcode, setting its XDimension in pixel units, and saving it as a PNG file. Shows how to control barcode size and resolution.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and image resolution using the BarcodeGenerator class. Typical use cases include creating high‑resolution barcodes for printing or digital display where precise sizing is required. Developers often need to adjust these settings to meet branding or scanning requirements.
// Prompt: Generate a PNG barcode using its XDimension Unit with Pixels set to 250 at 96 dpi.
// Tags: code128, xdimension, pixels, resolution, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PNG barcode with custom XDimension (pixel unit) and resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the XDimension (module width) using pixel units
            generator.Parameters.Barcode.XDimension.Pixels = 250f;

            // Define the image resolution in dots per inch (DPI)
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}