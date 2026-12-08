// Title: Generate Auto DotCode barcode with Structured Append settings
// Description: Demonstrates creating a DotCode barcode with a specific payload, row count, and Structured Append parameters, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It covers setting barcode dimensions, configuring Structured Append mode (useful for splitting data across multiple symbols), and exporting to common image formats. Developers working with barcode creation, especially DotCode, can reference this pattern for similar use cases.
// Prompt: Generate an Auto DotCode barcode with payload '1234567890', rows 7, StructuredAppend count 4 id 1, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, structuredappend

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Auto DotCode barcode with Structured Append settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode.png");

        // Initialize the barcode generator for DotCode symbology with the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "1234567890"))
        {
            // Set the number of rows for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Configure Structured Append mode: total number of barcodes in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 4;

            // Configure Structured Append mode: identifier of this particular barcode in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}