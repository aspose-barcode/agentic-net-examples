// Title: Custom Foreground Color for MaxiCode Mode 2 Barcode
// Description: Demonstrates how to generate a MaxiCode Mode 2 barcode with a custom foreground color using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to customize visual properties such as bar color for MaxiCode symbology. It uses the BarcodeGenerator class together with EncodeTypes, MaxiCodeMode, and BarCodeImageFormat to create PNG images. Developers often need to adjust colors, dimensions, and modes when integrating barcodes into branding or UI designs.
// Prompt: Apply a custom foreground color to a MaxiCode Mode 2 barcode using the generator's ForeColor property.
// Tags: maxicode, foreground color, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates applying a custom foreground color to a MaxiCode Mode 2 barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and saves it to a temporary directory.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define special control characters used in MaxiCode data
        string gs = "\u001d"; // Group Separator
        string rs = "\u001e"; // Record Separator
        string eot = "\u0004"; // End Of Transmission

        // Build the codetext according to MaxiCode Mode 2 format
        string codetext = $"[)>{rs}01{gs}B1050{gs}056{gs}001{gs}CUSTOM FOREGROUND{eot}";

        // Define the full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "MaxiCodeMode2_CustomColor.png");

        // Create and configure the barcode generator
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set the MaxiCode mode to Mode 2
            gen.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Apply a custom foreground (bar) color
            gen.Parameters.Barcode.BarColor = Color.Blue;

            // Optionally adjust the module (pixel) size for better visibility
            gen.Parameters.Barcode.XDimension.Pixels = 15f;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}