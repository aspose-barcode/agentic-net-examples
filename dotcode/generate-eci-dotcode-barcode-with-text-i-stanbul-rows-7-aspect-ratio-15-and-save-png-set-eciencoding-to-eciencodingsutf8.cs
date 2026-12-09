// Title: Generate ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode using ECI encoding for the Turkish word “İstanbul”, configuring rows and aspect ratio, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with Extended Channel Interpretation (ECI). It shows how to use the BarcodeGenerator class, set DotCode parameters such as EncodeMode, ECIEncoding, Rows, and AspectRatio, and export the result to a PNG file. Developers working with international text and needing precise control over DotCode layout can reference this pattern.
/// Prompt: Generate an ECI DotCode barcode with text 'İstanbul', rows 7, aspect ratio 1.5, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
/// Tags: dotcode, eci, barcode, generation, png, aspose.barcode, utf8

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ECI‑enabled DotCode barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures ECI encoding, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Create a BarcodeGenerator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "İstanbul"))
        {
            // Configure DotCode-specific settings:
            // - Use ECI encoding mode.
            // - Set the ECI character set to UTF‑8.
            // - Define the number of rows and the aspect ratio.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
            generator.Parameters.Barcode.DotCode.Rows = 7;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}