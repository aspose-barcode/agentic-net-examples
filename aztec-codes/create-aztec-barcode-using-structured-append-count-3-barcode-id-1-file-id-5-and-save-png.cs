// Title: Create Aztec barcode with Structured Append and save as PNG
// Description: Demonstrates how to generate an Aztec barcode using Structured Append with a count of 3, barcode ID 1, and file ID 5, then save it as a PNG image.
// Category-Description: Examples of barcode generation with Aspose.BarCode focusing on advanced Aztec features. This sample uses the BarcodeGenerator class and its Parameters.Barcode.Aztec properties to configure Structured Append, a technique for linking multiple barcodes. Developers often need to create multi-part Aztec codes for data segmentation, then export them to common image formats such as PNG.
// Prompt: Create Aztec barcode using Structured Append count 3, barcode ID 1, file ID 5, and save PNG.
// Tags: aztec, structured-append, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an Aztec barcode with Structured Append settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures Structured Append, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecStructuredAppend.png");

        // Initialize the barcode generator for Aztec symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set Structured Append properties: total count, barcode ID, and file ID.
            generator.Parameters.Barcode.Aztec.StructuredAppendBarcodesCount = 3;
            generator.Parameters.Barcode.Aztec.StructuredAppendBarcodeId = 1;
            generator.Parameters.Barcode.Aztec.StructuredAppendFileId = "5";

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}