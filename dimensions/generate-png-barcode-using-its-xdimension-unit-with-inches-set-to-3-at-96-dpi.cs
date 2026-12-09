// Title: Generate PNG barcode with XDimension in inches at 96 DPI
// Description: Demonstrates creating a Code128 barcode, setting its XDimension to 3 inches, and saving it as a PNG image with a resolution of 96 DPI.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce high‑resolution barcodes for print or digital media. Typical use cases include generating product labels, shipping tags, or any scenario where precise sizing and DPI control are required. Developers often need to adjust XDimension units and image resolution to meet printing specifications.
// Prompt: Generate a PNG barcode using its XDimension Unit with Inches set to 3 at 96 dpi.
// Tags: barcode, code128, generation, png, xdimension, inches, resolution, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a PNG barcode using XDimension measured in inches and a specific DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode, configures XDimension and resolution, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define output directory in the temporary folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set XDimension to 3 inches (size of the smallest bar)
            generator.Parameters.Barcode.XDimension.Inches = 3f;

            // Set image resolution to 96 DPI
            generator.Parameters.Resolution = 96f;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}