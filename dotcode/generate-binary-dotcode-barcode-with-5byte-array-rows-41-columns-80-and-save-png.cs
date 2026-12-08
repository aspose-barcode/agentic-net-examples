// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Creates a DotCode barcode in binary mode using a 5‑byte array, configures rows and columns, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator with EncodeTypes.DotCode. It shows setting DotCode specific parameters such as EncodeMode, Rows, and Columns, and encoding raw binary data. Developers working with 2‑D barcodes can refer to this pattern for creating custom DotCode symbols for inventory, tracking, or authentication purposes.
// Prompt: Generate a Binary DotCode barcode with 5-byte array, rows 41, columns 80, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode, encode, 2d barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a binary DotCode barcode from a byte array and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode generator,
    /// encodes binary data, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "dotcode_binary.png");

        // Binary data to encode (5 bytes).
        byte[] data = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05 };

        // Initialize the barcode generator for DotCode symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set DotCode specific parameters: binary mode, rows, and columns.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}