// Title: Generate ECI DotCode barcode with UTF-8 text and Structured Append
// Description: Demonstrates creating a DotCode barcode using ECI encoding for Unicode text, configuring rows and Structured Append parameters, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with ECI encoding and Structured Append features. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode-specific parameters to produce high‑density 2‑D barcodes for multilingual data. Developers often need to generate DotCode barcodes with custom row counts, structured append for splitting data across multiple symbols, and UTF‑8 encoding for international characters.
// Prompt: Generate an ECI DotCode barcode with text 'Köln', rows 7, StructuredAppend 4/3, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, structuredappend, png, aspnet.barcode, barcode generation, utf8

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ECI‑encoded DotCode barcode with Structured Append and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_Koln.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Köln"))
        {
            // Enable ECI mode and set the encoding to UTF‑8.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Configure Structured Append: total of 4 barcodes, this is the 3rd barcode.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 4;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 3;

            // Set the number of rows for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}