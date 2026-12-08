// Title: Generate DotCode barcode in Binary mode and save as PNG
// Description: Demonstrates how to create a DotCode barcode using binary data and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and DotCodeEncodeMode to produce DotCode barcodes. Typical scenarios include encoding raw binary payloads for inventory, tracking, or authentication purposes. Developers often need to configure encoding modes and export the result to common image formats such as PNG.
// Prompt: Generate a DotCode barcode in Binary mode using byte array {0x01,0x02,0x03,0x04} and save as PNG.
// Tags: dotcode, binary, png, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode from binary data and saves it as a PNG file.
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

        // Binary data to be encoded into the barcode.
        byte[] data = new byte[] { 0x01, 0x02, 0x03, 0x04 };

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Configure the DotCode encoder to use Binary mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}