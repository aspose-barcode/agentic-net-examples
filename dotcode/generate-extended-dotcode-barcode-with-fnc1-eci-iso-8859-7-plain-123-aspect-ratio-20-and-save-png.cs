// Title: Generate Extended DotCode Barcode with FNC1 and ISO-8859-7 Encoding
// Description: Demonstrates how to create an Extended DotCode barcode that includes an FNC1 identifier and an ECI segment for ISO‑8859‑7, using Aspose.BarCode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on the DotCode symbology in Extended mode. It showcases the use of DotCodeExtCodetextBuilder, EncodeTypes, and barcode parameters such as ECIEncoding and AspectRatio. Developers often need to embed application identifiers (FNC1) and character set information (ECI) in barcodes for GS1 compliance and multilingual data support.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, plain '123', aspect ratio 2.0, and save PNG.
// Tags: dotcode, extended, fnc1, eci, iso_8859_7, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates an Extended DotCode barcode with FNC1 and ISO‑8859‑7 ECI,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "DotCodeExtended.png");

        // Build the extended codetext:
        // - Add the FNC1 format identifier.
        // - Add an ECI segment for ISO‑8859‑7 encoding with the plain text "123".
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, "123");
        string extendedCodetext = textBuilder.GetExtendedCodetext();

        // Create the barcode generator with DotCode symbology and the extended codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodetext))
        {
            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;
            generator.Parameters.Barcode.DotCode.AspectRatio = 2f;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}