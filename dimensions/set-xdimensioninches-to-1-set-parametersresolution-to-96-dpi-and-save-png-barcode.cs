// Title: Generate a Code128 barcode PNG with custom X-dimension and resolution
// Description: Demonstrates how to set the barcode's X-dimension to 1 inch and the image resolution to 96 dpi, then save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and generation parameters such as XDimension and Resolution. Typical scenarios include creating high‑resolution barcodes for print or screen display where precise sizing is required. Developers often need to adjust these settings to meet branding or scanning specifications.
// Prompt: Set XDimension.Inches to 1, set Parameters.Resolution to 96 dpi, and save PNG barcode.
// Tags: code128, xdimension, resolution, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom dimensions and resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures X-dimension and resolution, and saves as PNG.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 1 inch.
            generator.Parameters.Barcode.XDimension.Inches = 1f;

            // Set the image resolution to 96 dots per inch.
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}