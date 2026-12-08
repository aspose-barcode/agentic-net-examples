// Title: Generate DotCode barcode with Structured Append and save as PNG
// Description: This example creates an Auto DotCode barcode containing the text 'StructuredB', configures Structured Append with a count of 3 and an identifier of 2, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of DotCode symbology with Structured Append settings. It uses the BarcodeGenerator class and its Parameters.Barcode.DotCode properties to configure multi‑symbol barcodes, a common requirement for encoding larger data sets across several DotCode symbols. Developers looking for examples on configuring Structured Append, setting barcode text, and exporting to image formats will find this pattern useful.
// Prompt: Generate an Auto DotCode barcode with text 'StructuredB', StructuredAppend count 3 id 2, and save PNG.
// Tags: dotcode, structuredappend, generate, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a DotCode barcode with Structured Append settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures Structured Append, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeStructuredAppend.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "StructuredB"))
        {
            // Set Structured Append parameters: total number of symbols and the identifier for this symbol.
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3;
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            // Save the generated barcode image as a PNG file.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}