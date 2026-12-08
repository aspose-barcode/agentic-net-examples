// Title: Generate Code128 Barcode with Fixed XDimension
// Description: Demonstrates creating a Code128 barcode, disabling auto‑size, and setting a custom narrow bar width via XDimension.
// Category-Description: Shows how to use Aspose.BarCode's generation API to control barcode dimensions. The example uses BarcodeGenerator, EncodeTypes, and AutoSizeMode to produce a PNG image with a specific XDimension. Developers working with barcode rendering often need to disable automatic sizing and define exact bar widths for printing or UI requirements.
// Prompt: Create a barcode with AutoSizeMode set to None and define XDimension to control narrow bar width.
// Tags: code128, barcode generation, autosizemode, xdimension, png, aspose.barcode, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with AutoSizeMode disabled and a custom XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode image and saves it to the Output folder.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Disable automatic sizing so dimensions can be set manually
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Define the narrow bar width (XDimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}