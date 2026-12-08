// Title: Generate Code128 barcode with custom XDimension and BarWidthReduction and save as PNG
// Description: This example creates a Code128 barcode, sets the XDimension to 3 pixels and reduces the bar width by 1 pixel, then exports the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on barcode parameter customization such as XDimension and BarWidthReduction. Uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating high‑resolution barcodes with precise sizing for printing or digital display.
// Prompt: Generate barcode with XDimension 3 pixels, BarWidthReduction 1 pixel, and export PNG image.
// Tags: code128, barcode, generation, xdimension, barwidthreduction, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode with specific dimension settings
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Reduce the bar width by 1 pixel for finer control over barcode appearance.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 1f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}