// Title: Generate Code128 Barcode and Export as PNG with Custom Settings
// Description: This example creates a Code128 barcode, disables auto‑sizing, sets the X‑dimension to 6 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates basic Aspose.BarCode generation operations, focusing on barcode symbology selection, parameter configuration, and image export. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers to produce barcodes for labeling, inventory, and packaging solutions.
// Prompt: Produce a Code128 barcode, set AutoSizeMode None, XDimension 6, and export PNG.
// Tags: code128,barcode,generation,autosizemode,xdimension,export,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a Code128 barcode with specific parameters
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the barcode, configures its appearance, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable automatic sizing so that custom dimensions are applied.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}