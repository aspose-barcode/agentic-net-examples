// Title: Generate Code128 Barcode with Default and White Background Colors
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode with default colors, then explicitly setting the background to white to verify default behavior.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce PNG images. Typical use cases include creating barcodes for product labeling, inventory tracking, and point‑of‑sale systems. Developers often need to customize visual properties such as background and foreground colors while preserving default rendering behavior.
/// Prompt: Generate a barcode with default colors and then change background to white to confirm default behavior.
/// Tags: barcode, code128, background, color, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with default colors
/// and then with an explicitly set white background to illustrate default behavior.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates an output directory, generates two barcode images, and writes their paths to the console.
    /// </summary>
    static void Main()
    {
        // Build a unique temporary folder for the output files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the two generated images
        string defaultPath = Path.Combine(outputDir, "default.png");
        string whiteBgPath = Path.Combine(outputDir, "white_background.png");

        // Generate barcode with default colors (no explicit background setting)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567"))
        {
            generator.Save(defaultPath, BarCodeImageFormat.Png);
        }

        // Generate barcode with background explicitly set to white
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567"))
        {
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Save(whiteBgPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images
        Console.WriteLine("Barcodes generated:");
        Console.WriteLine(defaultPath);
        Console.WriteLine(whiteBgPath);
    }
}