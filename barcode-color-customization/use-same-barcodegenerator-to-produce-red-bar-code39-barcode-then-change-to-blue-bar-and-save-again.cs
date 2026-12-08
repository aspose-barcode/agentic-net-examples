// Title: Generate Code39 barcodes with different bar colors
// Description: Demonstrates how to create a Code39 barcode, set the bar color to red, save it, then change the bar color to blue and save again.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance. Developers often need to modify visual properties such as bar color for branding or UI integration, and this snippet shows the typical workflow for generating and saving multiple variants of the same barcode.
// Prompt: Use the same BarcodeGenerator to produce a red‑bar Code39 barcode, then change to blue‑bar and save again.
// Tags: barcode, code39, barcolor, generation, png, aspose.barcode, aspnet

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code39 barcode, first with red bars and then with blue bars,
/// saving each version as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output directory, generates the barcode,
    /// changes its bar color, and saves both images.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Text to encode in the barcode
        string codeText = "12345";

        // Initialize the generator with Code39 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, codeText))
        {
            // Set bar color to red and save the image
            generator.Parameters.Barcode.BarColor = Color.Red;
            string redPath = Path.Combine(outputDir, "Code39_Red.png");
            generator.Save(redPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved red barcode to {redPath}");

            // Change bar color to blue and save the second image
            generator.Parameters.Barcode.BarColor = Color.Blue;
            string bluePath = Path.Combine(outputDir, "Code39_Blue.png");
            generator.Save(bluePath, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved blue barcode to {bluePath}");
        }
    }
}