// Title: Generate Code128 barcode with custom X-dimension and resolution, save as PNG
// Description: Demonstrates creating a Code128 barcode, setting X-dimension to 0.9 mm, adjusting image resolution to 275 dpi, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes for labeling, inventory, and packaging scenarios. Developers often need to customize barcode size, resolution, and output format to meet printing and scanning requirements.
// Prompt: Create barcode with XDimension.Millimeters 0.9, change resolution to 275 dpi, and write PNG.
// Tags: code128, xdimension, resolution, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating a barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode with custom dimensions and resolution, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 0.9 millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 0.9f;

            // Adjust the image resolution to 275 dots per inch.
            generator.Parameters.Resolution = 275f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}