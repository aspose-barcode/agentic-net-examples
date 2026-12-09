// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Creates a DotCode barcode in binary mode from a 7‑byte array, configures rows and columns, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class with DotCode symbology. It shows setting binary encoding, customizing matrix dimensions, and exporting the barcode to common image formats. Developers working with 2‑D barcodes such as DotCode often need to control layout parameters and encode raw binary data for applications like inventory tracking or secure labeling.
// Prompt: Generate a Binary DotCode barcode with 7-byte array, rows 41, columns 80, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode, encode, rows, columns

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
    /// Entry point that creates the barcode, configures parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // 7-byte array that will be encoded into the barcode
        byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Initialize the barcode generator for DotCode symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Configure the generator to use binary encoding mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the matrix dimensions: 41 rows and 80 columns (required sum to be odd)
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Assign the binary data as the code text for the barcode
            generator.SetCodeText(data);

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}