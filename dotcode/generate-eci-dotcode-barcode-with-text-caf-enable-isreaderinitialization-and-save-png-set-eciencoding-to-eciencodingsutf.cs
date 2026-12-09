// Title: Generate ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode using ECI encoding for UTF‑8 text "Café" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode symbology with ECI encoding, enable reader initialization, and export the result to a PNG file. It showcases the use of BarcodeGenerator, EncodeTypes, DotCodeEncodeMode, and ECIEncodings classes—common tasks for developers needing to embed Unicode data in barcodes for reliable scanning.
// Prompt: Generate an ECI DotCode barcode with text 'Café', enable IsReaderInitialization, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with ECI UTF‑8 encoding and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeECI.png");

        // Initialize the barcode generator for DotCode symbology with the text "Café".
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Café"))
        {
            // Set DotCode to use ECI encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding to correctly represent the accented character.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Enable reader initialization to allow scanners to recognize the barcode without prior configuration.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}