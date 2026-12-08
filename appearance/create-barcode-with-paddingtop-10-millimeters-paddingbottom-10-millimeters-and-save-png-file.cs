// Title: Generate Code128 barcode with top and bottom padding and save as PNG
// Description: Demonstrates how to set top and bottom padding in millimeters for a barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode padding parameters. Typical use cases include customizing barcode appearance for printing or embedding in documents, where precise margin control is required. Developers often need to adjust padding to meet layout specifications or scanner requirements.
// Prompt: Create barcode with Padding.Top 10 millimeters, Padding.Bottom 10 millimeters, and save PNG file.
// Tags: code128, padding, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode, applies top and bottom padding,
/// and saves the image as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures padding, and writes the PNG file to the Output folder.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists.

        // Build the full path for the resulting PNG file.
        string outPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set top and bottom padding to 10 millimeters each.
            generator.Parameters.Barcode.Padding.Top.Millimeters = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Millimeters = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}