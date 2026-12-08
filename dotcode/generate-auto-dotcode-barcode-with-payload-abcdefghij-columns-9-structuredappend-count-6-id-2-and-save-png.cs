// Title: Generate Auto DotCode barcode with Structured Append and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with a custom payload, configuring column count and Structured Append settings, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows setting DotCode-specific parameters such as column count and Structured Append mode, common tasks for developers needing high‑density 2‑D barcodes in automated labeling or inventory systems.
// Prompt: Generate an Auto DotCode barcode with payload 'ABCDEFGHIJ', columns 9, StructuredAppend count 6 id 2, and save PNG.
// Tags: dotcode, barcode-generation, png, aspose.barcodes, structuredappend

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating Auto DotCode barcode generation with Structured Append and PNG output.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAuto.png");

        // Initialize the barcode generator for DotCode with the specified payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "ABCDEFGHIJ"))
        {
            // Set the number of columns for the DotCode barcode.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Configure Structured Append: total count of barcodes in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 6;

            // Configure Structured Append: identifier of this barcode within the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            // Save the generated barcode as a PNG image to the defined path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}