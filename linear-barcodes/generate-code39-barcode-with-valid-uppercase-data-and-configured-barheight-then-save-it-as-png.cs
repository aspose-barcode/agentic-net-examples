// Title: Generate Code39 Barcode and Save as PNG
// Description: Creates a Code39 barcode with uppercase data, configures its bar height, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation for Code39 symbology. It uses the BarcodeGenerator class with EncodeTypes to create barcodes, configures visual parameters such as XDimension and BarHeight, and saves the output in a common image format. Developers working with barcode creation, customization, and image export will find this pattern useful for integrating barcode generation into .NET applications.
// Prompt: Generate a Code39 barcode with valid uppercase data and a configured BarHeight, then save it as PNG.
// Tags: code39, barcode, generation, png, aspose.barcode, barheight, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code39 barcode, customize its dimensions, and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39.png");

        // Create a BarcodeGenerator for Code39 symbology with the specified uppercase data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "HELLO123"))
        {
            // Set the X dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the bar height to 80 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 80f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}