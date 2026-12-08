// Title: Generate Auto DotCode Barcode with Structured Append and Save as PNG
// Description: This example creates an Auto DotCode barcode containing the text 'StructuredA', configures Structured Append with a count of 2 and an identifier of 1, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of DotCode symbology with Structured Append settings. It uses the BarcodeGenerator class and its Parameters.Barcode.DotCode properties to configure multi-part barcodes, a common requirement for encoding large data sets across multiple symbols. Developers working with DotCode or other 2D barcodes can reference this pattern for creating, customizing, and exporting barcodes in various image formats.
// Prompt: Generate an Auto DotCode barcode with text 'StructuredA', StructuredAppend count 2 id 1, and save PNG.
// Tags: dotcode,structuredappend,barcode,generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with Structured Append settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeStructuredAppend.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "StructuredA"))
        {
            // Configure Structured Append: set the total number of barcodes in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 2;
            // Set the identifier for this particular barcode within the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}