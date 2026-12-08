// Title: Generate Aztec Barcode with Extended Codetext Using AztecExtCodetextBuilder
// Description: Demonstrates building an extended codetext containing multiple ECI segments and plain text, configuring the Aztec barcode to use Extended encode mode, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aztec barcode generation category of Aspose.BarCode. It shows how to use the AztecExtCodetextBuilder to combine different character encodings (ECI) with plain text, set the AztecEncodeMode to Extended, and export the barcode image. Developers working with multi‑language data or needing precise encoding control often use these APIs to create Aztec symbols for scanning applications.
// Prompt: Build extended codetext with multiple ECICodetext segments via AztecExtCodetextBuilder, set EncodeMode Extended, and save PNG.
// Tags: aztec, extended codetext, eci, barcode generation, png, aspose.barcode, aztec encode mode, multiencoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Contains the entry point for generating an Aztec barcode with extended codetext.
/// </summary>
class Program
{
    /// <summary>
    /// Builds an extended codetext with several ECI segments, configures the Aztec barcode to use Extended mode,
    /// and saves the generated image as a PNG file.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare the output directory where the barcode image will be saved
        // ------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ------------------------------------------------------------
        // Build extended codetext:
        // - Add ECI segments with different encodings (Windows-1251, UTF-8, UTF-16BE)
        // - Add a plain text segment
        // ------------------------------------------------------------
        AztecExtCodetextBuilder builder = new AztecExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.Win1251, "Will");
        builder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        builder.AddECICodetext(ECIEncodings.UTF16BE, "犬Power狗");
        builder.AddPlainCodetext("Plain text");
        string extendedCodetext = builder.GetExtendedCodetext();

        // ------------------------------------------------------------
        // Generate the Aztec barcode using the extended codetext
        // - Set EncodeMode to Extended to enable multi‑encoding support
        // - Adjust X‑dimension for visual size
        // - Save the result as a PNG image
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, extendedCodetext))
        {
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.Extended;
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            string outputPath = Path.Combine(outputDir, "AztecExtended.png");
            generator.Save(outputPath, BarCodeImageFormat.Png);

            Console.WriteLine($"Aztec barcode saved to: {outputPath}");
        }
    }
}