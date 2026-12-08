// Title: Encode binary payload into a DataMatrix barcode and save as PNG
// Description: This example shows how to encode a byte array as binary data in a DataMatrix barcode using Aspose.BarCode, then save the resulting image as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode, focusing on DataMatrix symbology and binary encoding mode. It highlights the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to create machine‑readable codes, a common requirement for inventory, tracking, and data‑matrix applications. Developers looking for code‑first examples of binary payload encoding will find this pattern useful.
// Prompt: Encode binary payload from byte array {0xFF,0xEE,0xDD,0xCC} using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a binary payload into a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the binary payload to encode
        byte[] payload = { 0xFF, 0xEE, 0xDD, 0xCC };

        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixBinary.png");

        // Ensure the target directory exists before saving
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a DataMatrix barcode generator
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Assign the binary payload as the code text
            generator.SetCodeText(payload);

            // Configure the DataMatrix encoder to treat the payload as binary data
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}