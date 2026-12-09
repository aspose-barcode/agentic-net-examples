// Title: Generate Code128 barcode with custom X-dimension and resolution, save as PNG
// Description: Demonstrates how to create a Code128 barcode, adjust its X-dimension to 0.6 inches, set the image resolution to 180 dpi, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and generation parameters such as XDimension and Resolution. Typical use cases include customizing barcode size and image quality for printing or digital display. Developers often need to tweak these settings to meet specific layout or scanning requirements.
/// Prompt: Instantiate generator, apply XDimension.Inches 0.6, change resolution to 180 dpi, and save resulting PNG.
/// Tags: code128, xdimension, resolution, png, barcodegenerator, generation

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
    /// Generates a Code128 barcode with a custom X-dimension and resolution, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 0.6 inches
            generator.Parameters.Barcode.XDimension.Inches = 0.6f;

            // Set the image resolution to 180 dots per inch
            generator.Parameters.Resolution = 180f;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}