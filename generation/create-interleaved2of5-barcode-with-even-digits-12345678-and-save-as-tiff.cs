// Title: Generate Interleaved2of5 barcode and save as TIFF
// Description: Demonstrates creating an Interleaved 2 of 5 barcode from an even‑digit string and writing it to a TIFF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Interleaved2of5. Typical use cases include encoding numeric data for inventory, shipping, or retail applications where Interleaved 2 of 5 is required. Developers often need to generate barcodes programmatically and export them to common image formats such as TIFF for printing or archival.
// Prompt: Create an Interleaved2of5 barcode with even digits "12345678" and save as TIFF.
// Tags: interleaved2of5, barcode generation, tiff, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an Interleaved2of5 barcode and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes it to the file system.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "interleaved2of5.tiff");

        // Create a barcode generator for the Interleaved2of5 symbology with the numeric data "12345678".
        using (var generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, "12345678"))
        {
            // Save the generated barcode image as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}