// Title: Generate Dutch KIX barcode and save as PNG
// Description: This example creates a Dutch KIX barcode with the value "123456ASPOSE", sets the bar height to 60 pixels, and saves it as a PNG image.
// Category-Description: Aspose.BarCode barcode generation examples – demonstrates how to use the BarcodeGenerator class with EncodeTypes to create various symbologies, configure parameters such as bar height, and export images in formats like PNG. Common tasks include setting dimensions, choosing symbology, and saving to file, useful for developers integrating barcode creation into .NET applications.
// Prompt: Generate a Dutch KIX barcode, set BarHeight.Pixels 60, and save the PNG file.
// Tags: dutchkix, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Dutch KIX barcode, configuring its height, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DutchKIX.png");

        // Initialize the barcode generator with Dutch KIX symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, "123456ASPOSE"))
        {
            // Set the barcode bar height to 60 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 60;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}