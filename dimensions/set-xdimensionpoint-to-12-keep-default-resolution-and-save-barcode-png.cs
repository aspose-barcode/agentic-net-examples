// Title: Generate Code128 Barcode PNG with Custom X-Dimension
// Description: Demonstrates how to create a Code128 barcode, set its X-dimension to 12 points, and save it as a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcode images. Typical scenarios include creating product labels, shipping tags, or any application that requires programmatic barcode creation with custom sizing. Developers often need to adjust dimensions, resolution, and output format, making this pattern a common reference.
// Prompt: Set XDimension.Point to 12, keep default resolution, and save the barcode PNG.
// Tags: code128, barcode generation, png, xdimension, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, customizes its X-dimension,
/// and saves the result as a PNG image.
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

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 12 points; resolution remains default.
            generator.Parameters.Barcode.XDimension.Point = 12f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}