// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a Binary DotCode barcode from a byte array and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting binary data, configuring DotCode-specific parameters such as encode mode and row count, and exporting the result to a PNG file. Developers working with 2D barcodes often need to generate machine-readable symbols for data encoding, and this pattern illustrates the typical steps for DotCode creation.
// Prompt: Generate a Binary DotCode barcode with byte array {0xFF,0x00,0xFF}, rows 5, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Binary DotCode barcode from a byte array
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Prepare the binary data to encode: {0xFF, 0x00, 0xFF}.
        byte[] data = new byte[] { 0xFF, 0x00, 0xFF };

        // Initialize the barcode generator for the DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Set the DotCode encode mode to Binary.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Specify the number of rows for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 5;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}