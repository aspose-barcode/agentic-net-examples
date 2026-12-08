// Title: Generate an ECI DotCode barcode with UTF‑8 text and Structured Append
// Description: Demonstrates how to create a DotCode barcode using ECI encoding (UTF‑8) for Unicode text, configure row count, and apply Structured Append settings.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DotCode parameters. Developers often need to produce high‑density 2‑D barcodes with international characters and combine multiple symbols via Structured Append for larger data payloads. The snippet shows typical API calls for setting encoding, layout, and saving the result as a PNG image.
// Prompt: Generate an ECI DotCode barcode with text 'Łódź', rows 7, StructuredAppend 7/3, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with ECI (UTF‑8) encoding,
/// configures row count and Structured Append parameters, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Łódź"))
        {
            // Configure DotCode-specific parameters.

            // Use ECI (Extended Channel Interpretation) encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Set the ECI character set to UTF‑8 to support Unicode characters.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Specify the number of rows for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Structured Append settings:
            // - Total number of barcodes in the sequence: 7
            // - Identifier of this barcode within the sequence: 3
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 7;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 3;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}