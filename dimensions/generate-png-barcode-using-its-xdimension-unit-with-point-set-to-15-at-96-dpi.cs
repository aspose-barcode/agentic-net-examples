// Title: Generate PNG barcode with custom XDimension point size
// Description: Demonstrates creating a Code128 barcode image with XDimension set to 15 points and a resolution of 96 DPI, saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode dimensions and image resolution using the BarcodeGenerator class. Typical use cases include producing high‑quality barcode images for printing or digital display, where precise sizing and DPI control are required. Developers often need to adjust XDimension and resolution to meet branding or scanning standards.
// Prompt: Generate a PNG barcode using its XDimension Unit with Point set to 15 at 96 dpi.
// Tags: code128, xdimension, point, resolution, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a PNG barcode with custom XDimension and resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves a Code128 barcode image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the XDimension (module width) to 15 points
            generator.Parameters.Barcode.XDimension.Point = 15f;

            // Define the image resolution as 96 DPI
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}