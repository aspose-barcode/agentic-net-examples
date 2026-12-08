// Title: Generate ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode using ECI encoding (UTF‑8) for the text “Łukasz”, configuring rows, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with Extended Channel Interpretation (ECI). It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode parameters such as EncodeMode, ECIEncoding, and Rows. Developers often need to generate DotCode barcodes that support non‑ASCII characters, specify row count, and output common image formats like PNG.
// Prompt: Generate an ECI DotCode barcode with text 'Łukasz', rows 5, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, utf8, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ECI DotCode barcode with UTF‑8 text and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures ECI encoding and rows, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output PNG image
        string outputPath = Path.Combine(Path.GetTempPath(), "DotCode_ECI.png");

        // Initialize the barcode generator with DotCode symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Łukasz"))
        {
            // Set the encode mode to ECI to support extended character sets
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify UTF-8 as the ECI encoding for the barcode data
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Configure the barcode to use 5 rows
            generator.Parameters.Barcode.DotCode.Rows = 5;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}