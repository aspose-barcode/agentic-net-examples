// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a DotCode barcode in binary mode from a byte array, enabling reader initialization, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.DotCode. It covers setting binary data, configuring DotCode parameters such as EncodeMode and IsReaderInitialization, and exporting the result to a PNG file. Developers working with 2D barcodes can refer to this pattern for creating machine‑readable DotCode symbols in .NET applications.
// Prompt: Generate a Binary DotCode barcode with byte array {0x01,0x02,0x03}, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, binary, barcode generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a binary DotCode barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures binary DotCode settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "dotcode_binary.png");

        // Binary data to encode in the DotCode barcode
        byte[] data = new byte[] { 0x01, 0x02, 0x03 };

        // Initialize the barcode generator for DotCode symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the raw binary data as the code text
            generator.SetCodeText(data);

            // Configure DotCode to use binary encoding mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Enable reader initialization to embed initialization pattern
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}