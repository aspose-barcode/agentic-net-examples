// Title: Generate Code128 barcode PNG with custom XDimension and resolution
// Description: Demonstrates setting XDimension to 30 points and resolution to 220 dpi before saving a Code128 barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator, EncodeTypes, and Parameters classes. Typical use cases include customizing size and image quality for printing or digital display. Developers often need to adjust XDimension and resolution to meet branding or scanning requirements.
// Prompt: Apply XDimension.Point 30, modify resolution to 220 dpi, then generate and store PNG.
// Tags: code128, barcode-generation, png, xdimension, resolution, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with custom XDimension and resolution, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure the XDimension to 30 points (controls bar width)
            generator.Parameters.Barcode.XDimension.Point = 30f;

            // Set the image resolution to 220 dots per inch
            generator.Parameters.Resolution = 220f;

            // Render and save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}