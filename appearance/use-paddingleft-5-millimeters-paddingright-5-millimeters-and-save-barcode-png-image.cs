// Title: Generate Code128 barcode with 5 mm left/right padding and save as PNG
// Description: Demonstrates creating a Code128 barcode, applying 5 mm padding on both left and right sides, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes for labeling, inventory, and packaging applications. Developers often need to customize barcode appearance, such as padding, size, and format, before exporting to common image types.
// Prompt: Use Padding.Left 5 millimeters, Padding.Right 5 millimeters, and save barcode PNG image.
// Tags: code128, barcode, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with specific padding and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, applies padding, saves the file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set left padding to 5 millimeters.
            generator.Parameters.Barcode.Padding.Left.Millimeters = 5f;

            // Set right padding to 5 millimeters.
            generator.Parameters.Barcode.Padding.Right.Millimeters = 5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}