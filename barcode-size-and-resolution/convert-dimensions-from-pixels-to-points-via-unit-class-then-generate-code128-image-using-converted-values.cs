// Title: Convert Pixels to Points and Generate Code128 Barcode Image
// Description: Demonstrates converting a barcode's X-dimension from pixels to points using the Unit class, then creates a Code128 barcode image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode dimensions, perform unit conversions, and save the result as an image. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers to customize barcode appearance and output format in .NET applications.
// Prompt: Convert dimensions from Pixels to Points via Unit class, then generate Code128 image using converted values.
// Tags: code128, barcode generation, image output, unit conversion, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that converts barcode X-dimension from pixels to points and generates a Code128 barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, sets barcode dimensions, performs unit conversion, and saves the image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "code128.png");

        // Define the barcode's X-dimension in pixels (module width)
        float pixels = 5f;

        // Initialize the barcode generator for Code128 symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Assign the X-dimension using the pixel value
            generator.Parameters.Barcode.XDimension.Pixels = pixels;

            // Convert the pixel value to points via the Unit class (1 point = 1/72 inch)
            float points = generator.Parameters.Barcode.XDimension.Point;

            // Apply the converted points value back to the generator (optional demonstration)
            generator.Parameters.Barcode.XDimension.Point = points;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}