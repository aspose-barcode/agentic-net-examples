// Title: Generate Code128 Barcode PNG with 12 mm Left/Right Padding
// Description: Demonstrates how to create a Code128 barcode, set left and right padding to 12 millimeters, and save the result as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes for labeling, packaging, and inventory systems. Developers often need to customize barcode appearance, such as padding and image format, to meet printing and scanning requirements. The snippet serves as a searchable reference for generating padded PNG barcodes with Aspose.BarCode.
// Prompt: Use Padding.Left 12 millimeters, Padding.Right 12 millimeters, and generate PNG barcode file.
// Tags: code128, padding, png, barcode generation, aspose.barcode, barcodegenerator, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with specific left and right padding
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output directory, configures barcode padding, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG barcode image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Text to encode in the barcode
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set left and right padding to 12 millimeters
            generator.Parameters.Barcode.Padding.Left.Millimeters = 12f;
            generator.Parameters.Barcode.Padding.Right.Millimeters = 12f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}