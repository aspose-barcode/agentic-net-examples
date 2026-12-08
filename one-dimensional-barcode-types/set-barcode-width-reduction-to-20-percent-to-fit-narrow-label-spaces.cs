// Title: Barcode Width Reduction Example with Code128
// Description: Demonstrates how to reduce the bar width of a Code128 barcode by 20 percent to fit narrow label spaces.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It shows setting the X‑dimension (module width) and applying a BarWidthReduction to accommodate tight label layouts—common tasks for developers creating printable barcodes for inventory, shipping, or retail.
// Prompt: Set barcode width reduction to 20 percent to fit narrow label spaces.
// Tags: barcode, width reduction, code128, aspose.barcode, image generation, png, label printing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with a 20 percent bar width reduction and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode generator,
    /// applies a 20 percent width reduction, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarWidthReductionDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "Code128_Reduction20.png");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Set the module (X) dimension to 10 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Reduce the bar width by 20 percent (2 pixels of the 10‑pixel module)
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 2;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}