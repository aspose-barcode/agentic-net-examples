// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: Creates a DotCode barcode from a binary byte array and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.DotCode. It covers setting binary data, configuring DotCode-specific parameters such as encode mode, rows, and structured append, and saving the result in PNG format. Developers working with 2‑D barcodes often need to customize these settings for inventory, tracking, or data‑matrix applications.
// Prompt: Generate a Binary DotCode barcode with bytes AA BB CC DD EE FF, rows 7, StructuredAppend 2/1, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a binary DotCode barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode.
    /// </summary>
    static void Main()
    {
        try
        {
            // Define the output file path in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

            // Byte array to encode: AA BB CC DD EE FF.
            byte[] data = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF };

            // Initialize the barcode generator for DotCode symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
            {
                // Assign the binary data to the barcode.
                generator.SetCodeText(data);

                // Configure DotCode-specific parameters.
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Use binary encoding.
                generator.Parameters.Barcode.DotCode.Rows = 7; // Set the number of rows (columns are auto‑calculated).

                // Structured Append settings: total of 2 barcodes, this is the first (ID = 1).
                generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 2;
                generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"DotCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}