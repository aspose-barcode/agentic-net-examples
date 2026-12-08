// Title: Generate MaxiCode barcode from byte array and save as PNG
// Description: Demonstrates creating a MaxiCode barcode using a raw byte array payload and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCodeMode to encode arbitrary binary data. Developers often need to generate MaxiCode barcodes for shipping and logistics applications, where raw payloads must be embedded directly into the barcode image.
// Prompt: Generate a MaxiCode barcode from byte array payload and save as PNG.
// Tags: maxicode, barcode, generation, byte array, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a MaxiCode barcode from a byte array and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a sample byte array payload representing the data to encode.
        byte[] payload = new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F, 0x20, 0x4D, 0x61, 0x78, 0x69, 0x43, 0x6F, 0x64, 0x65 };

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode.png");

        // Initialize the MaxiCode barcode generator with an empty codetext (will be set via raw bytes).
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, string.Empty))
        {
            // Assign the raw byte payload directly to the barcode's codetext.
            generator.SetCodeText(payload);

            // Configure the MaxiCode mode to Mode4, which supports arbitrary text/byte streams.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Optionally adjust the module (dot) size for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Render and save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}