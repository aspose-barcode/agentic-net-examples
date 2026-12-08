// Title: Set Bottom Padding and Export Barcode as PNG
// Description: Demonstrates how to set the bottom padding of a barcode to 10 mm while leaving other sides at their defaults, then save the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize barcode appearance and export formats. Developers often need to adjust padding, margins, or other visual parameters before rendering barcodes for print or web use.
// Prompt: Set Padding.Bottom to 10 millimeters while other sides remain default, and export barcode as PNG.
// Tags: code128, padding, png, aspose.barcode, barcode generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Code128 barcode, sets the bottom padding to 10 mm,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a barcode generator for Code128 with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set only the bottom padding to 10 millimeters; other sides keep default values.
            generator.Parameters.Barcode.Padding.Bottom.Millimeters = 10f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}