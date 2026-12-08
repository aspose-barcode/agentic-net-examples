// Title: Generate Code128 barcode with custom padding for scanner tolerance
// Description: Demonstrates how to create a Code128 barcode image with specific left, top, right, and bottom padding to improve scanner tolerance.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to adjust barcode margins and padding to meet scanning requirements, especially when integrating barcodes into printed materials or UI elements. The snippet illustrates typical steps: setting up output paths, configuring barcode parameters, and saving the image.
// Prompt: Provide example showing how to generate barcode with custom margin and padding settings for scanner tolerance.
// Tags: barcode symbology, generation, padding, margin, scanner tolerance, png, aspose.barcode, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with custom padding settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Barcode content and output file path
        string codeText = "1234567890";
        string outputPath = Path.Combine(outputDir, "BarcodeWithPadding.png");

        // Create a BarcodeGenerator for Code128 with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Optional: set the module (X) dimension in points (controls barcode size)
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Configure individual padding values (left, top, right, bottom) in points
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}