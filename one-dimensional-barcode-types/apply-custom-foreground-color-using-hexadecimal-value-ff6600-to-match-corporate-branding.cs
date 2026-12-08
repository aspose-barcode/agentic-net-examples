// Title: Custom Foreground Color for Barcode Generation
// Description: Demonstrates how to set a custom foreground (bar) color using a hexadecimal value when generating a barcode image with Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. Typical scenarios include branding‑consistent barcode creation for packaging, inventory, or marketing materials. Developers often need to customize visual aspects such as colors, fonts, and image formats, and this snippet illustrates the straightforward API calls required.
// Prompt: Apply custom foreground color using hexadecimal value #FF6600 to match corporate branding.
// Tags: barcode, code128, color, png, aspose.barcode, generation, custom-foreground-color

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with a custom foreground color and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary output folder, configures the barcode generator,
    /// applies a corporate orange color to the bars, saves the image, and writes the file location to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for Code128 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Apply the corporate orange foreground color (hex #FF6600) to the barcode bars
            generator.Parameters.Barcode.BarColor = Color.FromArgb(255, 102, 0);

            // Render and save the barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode generated at: " + outputPath);
    }
}