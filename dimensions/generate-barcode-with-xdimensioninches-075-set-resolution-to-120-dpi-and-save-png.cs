// Title: Generate Code128 barcode with custom X-dimension and resolution, saved as PNG
// Description: Demonstrates how to create a Code128 barcode, set the X-dimension to 0.75 inches, adjust the image resolution to 120 dpi, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and generation parameters such as XDimension and Resolution. Typical scenarios include creating high‑resolution barcodes for printing or digital media where precise module size and image quality are required. Developers often need to customize these settings to meet printing standards or UI requirements.
// Prompt: Generate barcode with XDimension.Inches 0.75, set resolution to 120 dpi, and save PNG.
// Tags: code128, xdimension, resolution, png, generation, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom X-dimension and resolution, then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and format.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the module (X) dimension to 0.75 inches.
            generator.Parameters.Barcode.XDimension.Inches = 0.75f;

            // Set the image resolution to 120 DPI.
            generator.Parameters.Resolution = 120f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}