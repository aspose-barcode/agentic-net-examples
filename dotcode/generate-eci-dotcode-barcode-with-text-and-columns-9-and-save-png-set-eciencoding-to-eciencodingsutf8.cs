// Title: Generate an ECI DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode with ECI encoding (UTF-8) for the text "Ñandú" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with Extended Channel Interpretation (ECI). It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode parameters such as Columns, EncodeMode, and ECIEncoding. Developers often need to embed Unicode text in barcodes for international applications, and this pattern illustrates the typical steps to configure and render such barcodes.
// Prompt: Generate an ECI DotCode barcode with text 'Ñandú', columns 9, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode generation, png, aspnet, aspose.barcode, utf8

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an ECI‑enabled DotCode barcode and writes it to a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures ECI encoding, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Ñandú"))
        {
            // Set the number of columns for the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Enable Extended Channel Interpretation (ECI) mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding to correctly represent the Unicode characters.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Render the barcode and save it as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}