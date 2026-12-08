// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a DotCode barcode from an 11‑byte binary array, configuring rows, columns, and aspect ratio, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode parameters (Rows, Columns, AspectRatio, EncodeMode) to produce binary DotCode barcodes, a common requirement for compact data encoding in industrial and logistics applications.
// Prompt: Generate a Binary DotCode barcode with 11-byte array, rows 41, columns 80, aspect ratio 2.0, and save PNG.
// Tags: dotcode, binary, generate, png, aspose.barcodes, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a binary DotCode barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures DotCode settings, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeBinary.png");

        // 11-byte binary data to encode
        byte[] binaryData = new byte[] { 0x00, 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA };

        // Initialize the barcode generator for DotCode symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data as the code text
            generator.SetCodeText(binaryData);

            // Configure DotCode-specific parameters
            generator.Parameters.Barcode.DotCode.Rows = 41;               // Number of rows
            generator.Parameters.Barcode.DotCode.Columns = 80;            // Number of columns
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;      // Width-to-height ratio
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Binary encoding mode

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}