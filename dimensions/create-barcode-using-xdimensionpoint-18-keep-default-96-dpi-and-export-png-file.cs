// Title: Generate Code128 barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a Code128 barcode, setting the XDimension to 18 points, and exporting the result as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes programmatically. Typical scenarios include generating product labels, shipping tags, or inventory codes where developers need fine‑grained control over barcode dimensions and output formats.
// Prompt: Create barcode using XDimension.Point 18, keep default 96 dpi, and export PNG file.
// Tags: code128, barcode generation, xdimension, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, customizes its XDimension,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 18 points.
            generator.Parameters.Barcode.XDimension.Point = 18f;

            // Save the generated barcode image as PNG using default 96 DPI.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}