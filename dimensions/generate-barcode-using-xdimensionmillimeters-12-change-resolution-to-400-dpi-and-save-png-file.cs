// Title: Generate Code128 barcode with custom X-dimension and resolution, save as PNG
// Description: Demonstrates how to set the X-dimension in millimeters and adjust image resolution when generating a Code128 barcode using Aspose.BarCode, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and generation parameters such as XDimension and Resolution. Developers often need to customize barcode size and image quality for printing or digital display, and these APIs provide fine‑grained control. The snippet serves as a reference for creating high‑resolution barcodes in common image formats.
// Prompt: Generate barcode using XDimension.Millimeters 1.2, change resolution to 400 dpi, and save PNG file.
// Tags: code128, barcode, generation, png, resolution, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a specific X-dimension and resolution,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 1.2 millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 1.2f;

            // Set the image resolution to 400 DPI.
            generator.Parameters.Resolution = 400f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}