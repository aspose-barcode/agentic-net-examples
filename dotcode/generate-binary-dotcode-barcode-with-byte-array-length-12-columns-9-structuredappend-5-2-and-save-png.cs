// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Creates a DotCode barcode in binary mode with a custom byte array, sets column count and structured append parameters, then saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure DotCode specific properties such as EncodeMode, Columns, and Structured Append settings using the BarcodeGenerator class. Typical use cases include creating compact binary DotCode symbols for inventory or tracking applications where custom data payloads and multi-part barcodes are required. Developers often need to set these parameters to meet specific encoding standards and then export the barcode to common image formats.
// Prompt: Generate a Binary DotCode barcode with byte array length 12, columns 9, StructuredAppend 5/2, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode, encode, structuredappend

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Binary DotCode barcode with custom settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Prepare a byte array of length 12 with incremental values (0 to 11).
        byte[] data = new byte[12];
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)i;
        }

        // Initialize the barcode generator for DotCode symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Use binary encoding mode.
            generator.Parameters.Barcode.DotCode.Columns = 9; // Set the number of columns.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5; // Total barcodes in structured append.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2; // Identifier of this barcode within the sequence.

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}