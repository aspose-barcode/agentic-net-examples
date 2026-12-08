// Title: Generate DataBar Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Omnidirectional barcode using Aspose.BarCode, configuring XDimension and BarHeight, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarOmniDirectional. Typical use cases include encoding GS1 data for retail, generating high‑density barcodes for small items, and customizing visual parameters such as X‑dimension and bar height. Developers often need to adjust these settings to meet scanner specifications and print quality requirements.
// Prompt: Generate DataBar Omnidirectional barcode using EncodeTypes.DatabarOmniDirectional, set XDimension 5 pixels and BarHeight 40 pixels, save PNG.
// Tags: databaron, omnidirectional, barcode, generation, png, aspose.barcode, barcodegenerator, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataBar Omnidirectional barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures dimensions, and writes the file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarOmniDirectional.png");
        // Sample GS1 code text to encode
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with the desired symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, codeText))
        {
            // Set the X-dimension (module width) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;
            // Set the bar height to 40 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}