// Title: Generate DotCode barcode with Structured Append and save as PNG
// Description: Demonstrates how to enable Structured Append mode for a DotCode barcode, set the number of barcodes and the barcode ID, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on advanced DotCode settings such as Structured Append. It showcases the use of BarcodeGenerator, EncodeTypes, and the DotCode parameters to configure multi‑barcode sequences. Developers working with high‑density 2‑D barcodes can learn how to control barcode count and IDs for combined data encoding.
// Prompt: Enable structured append by setting StructuredAppendModeBarcodesCount to 5 and StructuredAppendModeBarcodeId to 2, generate barcode, and save PNG.
// Tags: dotcode,structuredappend,barcode,generation,png,aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with Structured Append settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "DotCodeStructuredAppend.png";

        // Create a BarcodeGenerator for DotCode with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Enable Structured Append and set the total number of barcodes in the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5;

            // Set the identifier of this particular barcode within the sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}