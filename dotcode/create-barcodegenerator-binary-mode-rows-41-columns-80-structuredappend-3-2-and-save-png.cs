// Title: Generate DotCode Barcode in Binary Mode with Structured Append and Save as PNG
// Description: Demonstrates creating a DotCode barcode using binary encoding, configuring rows, columns, and structured‑append parameters, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class together with DotCodeEncodeMode, DotCode parameters, and structured‑append settings to produce a custom DotCode symbol. Typical use cases include generating high‑density 2‑D barcodes for inventory, tracking, or data‑matrix applications where precise control over size and multi‑symbol sequencing is required.
// Prompt: Create a BarcodeGenerator, Binary mode, rows 41, columns 80, StructuredAppend 3/2, and save PNG.
// Tags: dotcode, binary, structuredappend, png, barcode generation, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with specific settings
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");
        // Text to be encoded in the barcode.
        string codeText = "SampleData";

        // Initialize the barcode generator for DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
        {
            // Configure the barcode to use binary encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the desired matrix size: 41 rows and 80 columns.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Enable Structured Append: total of 3 barcodes, this is the 2nd barcode in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}