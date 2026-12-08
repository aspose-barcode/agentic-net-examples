// Title: Generate a Planet barcode and save as PNG
// Description: Demonstrates creating a Planet symbology barcode with specific dimensions and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as BarHeight and XDimension using the BarcodeGenerator class. Typical use cases include creating custom barcodes for product labeling, inventory tracking, or document processing. Developers often need to adjust size properties and export the barcode image in various formats.
// Prompt: Generate a Planet barcode with BarHeight.Pixels 150, XDimension.Pixels 1, and save PNG.
// Tags: planet, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Planet barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, sets size parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PlanetBarcode.png");

        // Initialize generator for Planet symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set barcode height to 150 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 150;
            // Set X-dimension (module width) to 1 pixel
            generator.Parameters.Barcode.XDimension.Pixels = 1;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Planet barcode saved to: {outputPath}");
    }
}