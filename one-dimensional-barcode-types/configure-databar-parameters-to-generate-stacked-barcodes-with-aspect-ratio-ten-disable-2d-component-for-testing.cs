// Title: Generate Stacked DataBar Barcode with Custom Aspect Ratio
// Description: Demonstrates how to create a stacked DataBar barcode, set its aspect ratio to ten, and disable the 2D composite component.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DataBar parameters. Developers often need to customize DataBar symbologies for GS1 applications, adjusting dimensions, aspect ratios, and composite settings to meet scanning requirements.
// Prompt: Configure DataBar parameters to generate stacked barcodes with aspect ratio ten, disable 2D component for testing.
// Tags: databar, stacked, aspect-ratio, barcode-generation, png, aspose.barcodes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a stacked DataBar barcode with a custom aspect ratio and disabled 2D component.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "DataBarStackedExample.png");
        string outputDir = Path.GetDirectoryName(outputPath);

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // GS1 Application Identifier (AI) example required for DataBar symbologies
        string codeText = "(01)12345678901231";

        // Create a generator for the stacked DataBar symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarStacked, codeText))
        {
            // Optional: set the module size (pixel width of the smallest bar)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the stacked barcode height via aspect ratio (set to 10)
            generator.Parameters.Barcode.DataBar.AspectRatio = 10f;

            // Disable the 2D composite component for testing purposes
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = false;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}