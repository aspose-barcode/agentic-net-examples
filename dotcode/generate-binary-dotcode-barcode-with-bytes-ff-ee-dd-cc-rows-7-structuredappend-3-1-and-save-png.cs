// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Demonstrates creating a DotCode barcode in binary mode with custom data, configuring rows and structured append, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode to produce custom barcodes. Typical use cases include encoding binary payloads for inventory, tracking, or authentication systems where DotCode's high data density is beneficial. Developers often need to adjust parameters such as rows, encode mode, and structured append to meet specific scanning requirements.
// Prompt: Generate a Binary DotCode barcode with bytes FF EE DD CC, rows 7, StructuredAppend 3/1, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a binary DotCode barcode and saves it as a PNG file.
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

        // Initialize the barcode generator for DotCode symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the binary data to be encoded (FF EE DD CC).
            generator.SetCodeText(new byte[] { 0xFF, 0xEE, 0xDD, 0xCC });

            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Use binary encoding mode.
            generator.Parameters.Barcode.DotCode.Rows = 7; // Set the number of rows.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3; // Total barcodes in structured append.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1; // Position of this barcode in the sequence.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}