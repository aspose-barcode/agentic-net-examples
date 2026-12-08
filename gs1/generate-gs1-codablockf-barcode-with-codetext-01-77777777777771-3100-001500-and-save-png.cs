// Title: Generate GS1 Codablock-F barcode and save as PNG
// Description: Demonstrates creating a GS1 Codablock-F barcode using Aspose.BarCode, setting dimensions, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows typical configuration of barcode parameters such as XDimension and aspect ratio, which developers commonly adjust when creating GS1 Codablock-F symbols for product identification and packaging. Suitable for searches about generating GS1 Codablock-F barcodes in .NET.
// Prompt: Generate GS1 Codablock-F barcode with CodeText "(01)77777777777771(3100)001500" and save PNG.
// Tags: gs1, codablock-f, barcode, generation, png, aspose.barcodes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Codablock-F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the GS1-formatted code text to encode.
        string codeText = "(01)77777777777771(3100)001500";

        // Build the full output path for the PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CodablockF.png");

        // Initialize the barcode generator for Codablock-F with the specified code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the aspect ratio for the Codablock-F barcode.
            generator.Parameters.Barcode.Codablock.AspectRatio = 15;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 Codablock-F barcode saved to: {outputPath}");
    }
}