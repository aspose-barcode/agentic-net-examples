// Title: Generate DotCode Barcode in Binary Mode and Save as PNG
// Description: This example creates a DotCode barcode using binary encoding with a specific byte array, sets the number of rows, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for DotCode symbology. Shows how to configure binary encode mode, adjust row count, and export to PNG using BarcodeGenerator and related parameter classes. Useful for developers needing to embed compact binary data in DotCode barcodes for inventory, tracking, or data matrix applications.
// Prompt: Generate a DotCode barcode in Binary mode with byte array {0xAA,0xBB,0xCC,0xDD,0xEE}, rows 7, and save PNG.
// Tags: dotcode, binary, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode in binary mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeBinary.png");

        // Byte array to be encoded in the DotCode barcode (binary mode).
        byte[] data = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD, 0xEE };

        // Create a BarcodeGenerator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the barcode's data payload.
            generator.SetCodeText(data);

            // Configure the barcode to use binary encoding.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the number of rows for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}