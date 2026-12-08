// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates how to create a binary DotCode barcode from a byte array, configure its layout and aspect ratio, and export it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and DotCode parameters to produce custom 2‑D barcodes. Typical scenarios include encoding binary data for inventory, tracking, or authentication purposes where precise control over rows, columns, and aspect ratio is required. Developers often need to adjust module size and output format to integrate barcodes into reports, labels, or web applications.
// Prompt: Generate a Binary DotCode barcode with 9-byte array, rows 41, columns 80, aspect ratio 1.5, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a binary DotCode barcode from a byte array
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_binary.png");

        // 9‑byte array that will be encoded into the barcode.
        byte[] data = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9, 0xF8, 0xF7 };

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Configure the generator to use binary encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the desired number of rows and columns for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Adjust the aspect ratio to control the shape of the barcode.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Optionally define the size of each module (dot) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Provide the binary data as the code text for the barcode.
            generator.SetCodeText(data);

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}