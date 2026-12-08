// Title: Generate PNG barcode with XDimension in pixels
// Description: Demonstrates creating a Code128 barcode image saved as PNG, setting the X-dimension using pixel units and specifying resolution.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure barcode dimensions and resolution using the BarcodeGenerator class. Typical use cases include generating high‑resolution barcodes for printing or web display, where precise control over module size (X‑dimension) and DPI is required. Developers often need to adjust these settings to meet branding or scanning requirements.
// Prompt: Generate a PNG barcode using its XDimension Unit with Pixels set to 100 at 96 dpi.
// Tags: code128, barcode generation, png, xdimension, pixels, resolution, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a PNG barcode with specific XDimension and resolution settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves a Code128 barcode image using Aspose.BarCode.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) using pixel units
            generator.Parameters.Barcode.XDimension.Pixels = 100f;

            // Define the image resolution in dots per inch (DPI)
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}