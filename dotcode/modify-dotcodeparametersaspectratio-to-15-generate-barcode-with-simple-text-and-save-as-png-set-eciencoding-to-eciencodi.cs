// Title: Generate DotCode barcode with custom aspect ratio and UTF-8 ECI encoding
// Description: Demonstrates how to create a DotCode barcode, set a custom aspect ratio, enable UTF‑8 ECI encoding, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on configuring symbology‑specific parameters. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCodeParameters to customize DotCode barcodes—common when developers need precise visual control or multilingual data support. Typical scenarios include generating machine‑readable labels for inventory, shipping, or product tracking where aspect ratio and character encoding are critical.
// Prompt: Modify DotCodeParameters.AspectRatio to 1.5, generate barcode with simple text, and save as PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, barcode, generation, png, eci, aspectratio, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with a custom aspect ratio and UTF‑8 ECI encoding,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample Text"))
        {
            // Set the DotCode-specific aspect ratio to 1.5 (wide format).
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Configure the barcode to use UTF‑8 ECI encoding.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Enable ECI encoding mode for DotCode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}