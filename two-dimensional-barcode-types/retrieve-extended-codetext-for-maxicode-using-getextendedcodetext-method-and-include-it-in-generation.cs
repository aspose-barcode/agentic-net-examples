// Title: Generate MaxiCode barcode with extended CodeText
// Description: Demonstrates building an extended CodeText for a MaxiCode barcode using Aspose.BarCode's MaxiCodeExtCodetextBuilder and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on 2‑D barcode symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, MaxiCodeExtCodetextBuilder, and related parameter classes to create MaxiCode barcodes in standard and extended modes. Developers often need to embed multiple character sets or plain text in a single MaxiCode, which this pattern addresses.
// Prompt: Retrieve extended CodeText for MaxiCode using GetExtendedCodetext method and include it in generation.
// Tags: maxicode, extended codetext, barcode generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with extended CodeText using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds extended CodeText, configures the generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "MaxiCodeExtended.png");

        // Build extended CodeText containing multiple ECI-encoded segments and plain text
        var textBuilder = new MaxiCodeExtCodetextBuilder();
        textBuilder.AddECICodetext(ECIEncodings.Win1251, "Will");
        textBuilder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");
        textBuilder.AddECICodetext(ECIEncodings.UTF16BE, "犬Power狗");
        textBuilder.AddPlainCodetext("Plain text");
        string extendedCodeText = textBuilder.GetExtendedCodetext();

        // Generate the MaxiCode barcode using the extended CodeText
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, extendedCodeText))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 15f;
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Extended;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}