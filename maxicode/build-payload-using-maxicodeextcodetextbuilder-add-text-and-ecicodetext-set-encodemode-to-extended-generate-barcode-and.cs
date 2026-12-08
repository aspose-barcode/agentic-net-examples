// Title: Generate MaxiCode barcode with extended mode using MaxiCodeExtCodetextBuilder
// Description: Demonstrates building a MaxiCode payload with mixed ECI encodings, setting the encode mode to Extended, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on MaxiCode symbology. It showcases the use of BarcodeGenerator, MaxiCodeExtCodetextBuilder, and related parameter classes to create complex 2‑D barcodes. Developers often need to encode multilingual data with specific ECI encodings and adjust barcode settings such as X‑dimension and display text.
// Prompt: Build payload using MaxiCodeExtCodetextBuilder, add text and ECICodetext, set EncodeMode to Extended, generate barcode, and save as PNG.
// Tags: maxicode, extended mode, barcode generation, png, aspose.barcode, eci encoding, codetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode in Extended mode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the payload, configures the generator, and saves the image.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "MaxiCodeExtended.png");

        // Build the MaxiCode payload with mixed ECI encodings and plain text
        var textBuilder = new MaxiCodeExtCodetextBuilder();
        textBuilder.AddECICodetext(ECIEncodings.Win1251, "Will");
        textBuilder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        textBuilder.AddECICodetext(ECIEncodings.UTF16BE, "犬Power狗");
        textBuilder.AddPlainCodetext("Plain text");
        string codetext = textBuilder.GetExtendedCodetext();

        // Create the barcode generator for MaxiCode with the constructed codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set visual parameters: pixel size, encode mode, and display text
            generator.Parameters.Barcode.XDimension.Pixels = 15;
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Extended;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}