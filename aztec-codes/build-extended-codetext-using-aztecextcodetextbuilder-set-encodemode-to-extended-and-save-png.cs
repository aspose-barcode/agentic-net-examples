// Title: Generate Aztec Barcode with Extended Encode Mode and Custom Codetext
// Description: Demonstrates building an extended codetext using AztecExtCodetextBuilder, setting the Aztec encode mode to Extended, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to create 2‑D barcodes with mixed character encodings. It uses key API classes such as BarcodeGenerator, AztecExtCodetextBuilder, EncodeTypes, and AztecEncodeMode to construct an Aztec symbol in Extended mode. Developers often need this pattern when embedding multilingual or binary data in a single barcode for scanning applications.
// Prompt: Build extended codetext using AztecExtCodetextBuilder, set EncodeMode to Extended, and save PNG.
// Tags: aztec, extended, encode mode, barcode, png, aspose.barcode, codetext, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode using extended encode mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds extended codetext, configures the generator, and saves the barcode as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory and file path
        string outputDir = Path.Combine(Path.GetTempPath(), "AztecExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "AztecEncodeModeExtended.png");

        // Build extended codetext with multiple ECI encodings and plain text
        AztecExtCodetextBuilder textBuilder = new AztecExtCodetextBuilder();
        textBuilder.AddECICodetext(ECIEncodings.Win1251, "Will");
        textBuilder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        textBuilder.AddECICodetext(ECIEncodings.UTF16BE, "犬Power狗");
        textBuilder.AddPlainCodetext("Plain text");
        string extendedCodetext = textBuilder.GetExtendedCodetext();

        // Generate the Aztec barcode with Extended encode mode
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, extendedCodetext))
        {
            // Set visual parameters
            gen.Parameters.Barcode.XDimension.Pixels = 15f;
            gen.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.Extended;
            gen.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the barcode image as PNG
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}