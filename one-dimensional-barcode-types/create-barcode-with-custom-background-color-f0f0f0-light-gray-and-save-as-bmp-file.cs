// Title: Generate Code128 Barcode with Light Gray Background and Save as BMP
// Description: Demonstrates how to create a Code128 barcode, set a custom light‑gray background color, and export it to a BMP image file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to customize barcode appearance and output format. Developers often need to adjust visual properties such as background color and save barcodes in various raster formats for integration into reports, labels, or UI components.
// Prompt: Create a barcode with custom background color #F0F0F0 (light gray) and save as a BMP file.
// Tags: code128, barcode generation, bmp, background color, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a custom background color
/// and saves it as a BMP image using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output directory, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the BMP file.
        string outputPath = Path.Combine(outputDir, "barcode.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the background color to light gray (#F0F0F0).
            generator.Parameters.BackColor = Color.FromArgb(0xF0, 0xF0, 0xF0);
            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}