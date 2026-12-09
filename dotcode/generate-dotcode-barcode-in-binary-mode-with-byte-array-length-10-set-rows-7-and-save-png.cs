// Title: Generate DotCode Barcode in Binary Mode with Specific Rows and Save as PNG
// Description: This example creates a DotCode barcode using binary encoding with a 10‑byte data array, configures the barcode to have 7 rows, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the DotCode symbology. It covers setting EncodeMode, configuring rows, providing raw byte data, and exporting to common image formats. Developers working with 2‑D barcodes can use these APIs (BarcodeGenerator, EncodeTypes, DotCodeEncodeMode) to create custom DotCode symbols for inventory, tracking, or data‑matrix‑like applications.
// Prompt: Generate a DotCode barcode in Binary mode with byte array length 10, set rows 7, and save PNG.
// Tags: dotcode, binary, rows, png, aspose.barcode, barcode generation, 2d barcode, encode mode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode in binary mode with custom row count and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinaryRows7.png");

        // Sample byte array of length 10 to be encoded in binary mode.
        byte[] data = new byte[10] { 0x00, 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99 };

        try
        {
            // Initialize the barcode generator for DotCode symbology.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
            {
                // Configure the generator to use binary encoding.
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

                // Set the number of rows to 7; columns are auto‑determined.
                generator.Parameters.Barcode.DotCode.Rows = 7;

                // Assign the raw byte array as the barcode's data payload.
                generator.SetCodeText(data);

                // Render and save the barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"DotCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}