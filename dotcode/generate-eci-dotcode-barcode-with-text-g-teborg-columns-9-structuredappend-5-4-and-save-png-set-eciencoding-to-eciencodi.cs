// Title: Generate ECI DotCode barcode with UTF-8 text and Structured Append
// Description: Demonstrates creating a DotCode barcode using ECI (UTF-8) encoding for the string "Göteborg", configuring column count and Structured Append settings, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with ECI encoding and Structured Append features. It showcases the use of BarcodeGenerator, EncodeTypes, DotCodeEncodeMode, ECIEncodings, and related parameter properties. Developers often need to generate high‑density 2‑D barcodes that support Unicode text and multi‑symbol sequences, making this pattern useful for inventory, logistics, and document encoding scenarios.
// Prompt: Generate an ECI DotCode barcode with text 'Göteborg', columns 9, StructuredAppend 5/4, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, utf8, structuredappend, png, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ECI‑encoded DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the barcode with specified parameters and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Create a BarcodeGenerator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Göteborg"))
        {
            // Set the DotCode encoding mode to ECI (Extended Channel Interpretation).
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding to correctly represent the Swedish character.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Configure the number of columns in the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Set Structured Append parameters: total barcodes count = 5, current barcode ID = 4.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 4;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}