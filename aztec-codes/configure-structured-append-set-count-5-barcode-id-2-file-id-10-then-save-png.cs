// Title: DataMatrix Structured Append Example
// Description: Demonstrates configuring Structured Append for a DataMatrix barcode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology and advanced features like Structured Append. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrix parameters to combine multiple barcodes into a single image, a common requirement for splitting large data across several symbols. Developers often need to set barcode count, ID, and file ID before rendering the barcode to various formats.
// Prompt: Configure Structured Append: set count 5, barcode ID 2, file ID 10, then save PNG.
// Tags: datamatrix, structuredappend, barcode, generation, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the DataMatrix Structured Append demonstration.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a DataMatrix barcode with Structured Append settings and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixStructuredAppend.png");

        // Initialize the barcode generator for DataMatrix symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Configure Structured Append parameters.
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 5; // Total number of barcodes in the sequence.
            generator.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 2;    // Identifier for this barcode within the sequence.
            generator.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 10;    // File identifier shared across the sequence.

            // Render and save the barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}