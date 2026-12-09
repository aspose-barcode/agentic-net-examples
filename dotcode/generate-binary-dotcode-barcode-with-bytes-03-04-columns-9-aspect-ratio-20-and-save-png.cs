// Title: Generate a Binary DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode in binary mode with specific data, column count, and aspect ratio, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting binary data, configuring DotCode parameters such as columns and aspect ratio, and exporting the result to a common image format. Developers working with 2D barcodes can reference this pattern for custom barcode creation and image output.
// Prompt: Generate a Binary DotCode barcode with bytes 03 04, columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, binary, generate, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a binary DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Binary data to encode: 0x03, 0x04.
        byte[] data = new byte[] { 0x03, 0x04 };

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(data);

            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Use binary encoding mode.
            generator.Parameters.Barcode.DotCode.Columns = 9;                           // Set the number of columns.
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;                    // Set the aspect ratio.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}