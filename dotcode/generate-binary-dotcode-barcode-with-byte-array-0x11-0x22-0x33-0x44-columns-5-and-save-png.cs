// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a DotCode barcode in binary mode from a byte array and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with DotCode symbology. It shows setting encode mode, configuring columns, and exporting the barcode to an image file. Developers working with 2D barcodes such as DotCode often need to encode raw binary data and control layout parameters for scanning applications.
// Prompt: Generate a Binary DotCode barcode with byte array {0x11,0x22,0x33,0x44}, columns 5, and save PNG.
// Tags: dotcode, binary, barcode generation, png, aspose.barcode, encode types, columns

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a binary DotCode barcode from a byte array and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Byte array to be encoded in binary mode.
        byte[] data = new byte[] { 0x11, 0x22, 0x33, 0x44 };

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the raw binary data as the code text.
            generator.SetCodeText(data);

            // Configure DotCode-specific parameters: binary encode mode and column count.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;
            generator.Parameters.Barcode.DotCode.Columns = 5;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}