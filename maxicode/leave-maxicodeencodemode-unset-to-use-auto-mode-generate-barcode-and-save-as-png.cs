// Title: Generate MaxiCode barcode with auto encoding mode and save as PNG
// Description: Demonstrates creating a MaxiCode barcode using the default Auto encoding mode and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MaxiCode. Typical use cases include encoding shipping information, product tracking, and logistics labels where MaxiCode is required. Developers often need to generate barcodes quickly, choose appropriate encoding settings, and export them to common image formats such as PNG.
// Prompt: Leave MaxiCodeEncodeMode unset to use Auto mode, generate the barcode, and save as PNG.
// Tags: maxicode, barcode generation, png, aspose.barcode, encode types, auto mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode using the default Auto encoding mode
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output file
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG image
        string outputPath = Path.Combine(outputDir, "maxicode_auto.png");

        // Create a BarcodeGenerator for MaxiCode; EncodeMode is left unset to use Auto mode
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "犬Right狗"))
        {
            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}