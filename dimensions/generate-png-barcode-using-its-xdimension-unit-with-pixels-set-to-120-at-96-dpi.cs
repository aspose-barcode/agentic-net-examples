// Title: Generate PNG Code128 Barcode with XDimension in Pixels
// Description: Demonstrates how to create a Code128 barcode, set its XDimension using pixel units, configure resolution, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image format classes to produce barcodes. Typical use cases include creating printable barcodes for inventory, shipping, or product labeling where precise sizing and resolution are required. Developers often need to adjust XDimension, colors, and DPI to meet printing standards.
// Prompt: Generate a PNG barcode using its XDimension Unit with Pixels set to 120 at 96 dpi.
// Tags: code128, barcode generation, png, aspose.barcodes, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode, configures its XDimension in pixels,
/// sets the image resolution, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set XDimension to 120 pixels (controls the narrow bar width).
            generator.Parameters.Barcode.XDimension.Pixels = 120f;

            // Set the image resolution to 96 DPI.
            generator.Parameters.Resolution = 96f;

            // Optional: define foreground (barcode) and background colors.
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}