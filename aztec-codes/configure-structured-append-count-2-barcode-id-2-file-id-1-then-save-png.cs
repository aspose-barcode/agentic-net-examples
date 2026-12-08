// Title: DataMatrix Structured Append Example
// Description: Demonstrates configuring Structured Append parameters for a DataMatrix barcode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology and advanced features such as Structured Append. It shows how to set the number of barcodes, barcode ID, and file ID using the BarcodeGenerator and its Parameters API. Developers commonly use these settings to split large data across multiple DataMatrix symbols that can be reassembled by scanners.
// Prompt: Configure Structured Append count 2, barcode ID 2, file ID 1, then save PNG.
// Tags: datamatrix, structuredappend, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates setting Structured Append properties for a DataMatrix barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures Structured Append, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixStructuredAppend.png");

        try
        {
            // Initialize the barcode generator with DataMatrix symbology and sample data
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
            {
                // Set the X-dimension (module size) in pixels
                gen.Parameters.Barcode.XDimension.Pixels = 4;

                // Configure Structured Append settings:
                // - Number of barcodes in the sequence
                // - Identifier for this barcode within the sequence
                // - Identifier for the file (group) the sequence belongs to
                gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodesCount = 2;
                gen.Parameters.Barcode.DataMatrix.StructuredAppendBarcodeId = 2;
                gen.Parameters.Barcode.DataMatrix.StructuredAppendFileId = 1;

                // Save the generated barcode as a PNG image
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}