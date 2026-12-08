// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a byte array as binary payload in a DataMatrix barcode using Aspose.BarCode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology and binary encoding. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and image export options—common tasks for developers needing to embed raw binary data in barcodes for inventory, tracking, or data‑matrix applications.
// Prompt: Encode binary payload from byte array {0x00,0xFF,0xAA,0x55} using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary encoding, barcode generation, png output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataMatrix barcode from a binary byte array and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_binary.png");

        // Define the binary payload to encode
        byte[] payload = new byte[] { 0x00, 0xFF, 0xAA, 0x55 };

        // Initialize the barcode generator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary payload as the code text
            generator.SetCodeText(payload);

            // Configure the DataMatrix encoder to treat the payload as binary data
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}