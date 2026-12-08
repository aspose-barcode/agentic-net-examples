// Title: Configure Structured Append for DataMatrix and Save as PNG
// Description: Demonstrates how to set Structured Append parameters (count, barcode ID, file ID) for a DataMatrix barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology and advanced features like Structured Append. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode properties and produce image files. Developers working with batch barcode creation, multi-part data encoding, or inventory labeling often need to control Structured Append settings to combine multiple barcodes into a single logical message.
// Prompt: Configure Structured Append with count 10, barcode ID 7, file ID 3, then save PNG.
// Tags: datamatrix, structuredappend, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that configures Structured Append parameters for a DataMatrix barcode
/// and saves the generated barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixStructuredAppend.png");

        // Create a BarcodeGenerator for the DataMatrix symbology with the sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure Structured Append settings:
            // - Total number of barcodes in the sequence.
            // - Identifier of the current barcode within the sequence.
            // - Identifier of the file (used when multiple files are involved).
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 10;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 7;
            gen.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 3;

            // Save the generated barcode image as a PNG file to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}