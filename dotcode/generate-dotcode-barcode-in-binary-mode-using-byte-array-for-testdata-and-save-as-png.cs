// Title: Generate DotCode Barcode in Binary Mode and Save as PNG
// Description: This example creates a DotCode barcode using binary encoding from a byte array and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for DotCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCodeEncodeMode to produce binary-encoded barcodes, a common requirement for compact data representation in logistics and inventory systems. Developers looking for barcode creation, format-specific encoding, and image export can reference this pattern.
// Prompt: Generate a DotCode barcode in Binary mode using byte array for 'TestData' and save as PNG.
// Tags: dotcode, barcode, binary, png, generation, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a DotCode barcode in binary mode from a byte array
/// and save the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Sample binary data to encode into the DotCode barcode.
        byte[] testData = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(testData);

            // Configure the DotCode encoder to use binary mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}