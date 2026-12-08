// Title: Generate Extended DotCode barcode with FNC1 and ISO-8859-7 ECI
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier, an ISO‑8859‑7 ECI segment, and plain text "LMN", then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology and extended codetext handling. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameter settings such as EncodeMode, ECIEncoding, and column count. Developers often need to embed application identifiers, ECI data, and custom text in DotCode barcodes for inventory, logistics, and data‑matrix‑like applications.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, plain 'LMN', columns 9, and save PNG.
// Tags: dotcode, extended, fnc1, eci, iso_8859_7, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of an Extended DotCode barcode with FNC1, ISO‑8859‑7 ECI, and plain text, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the generator, and writes the barcode image.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        // Full path for the resulting PNG file
        string outPath = Path.Combine(outputDir, "DotCodeExtended.png");

        // Build extended codetext: FNC1 identifier, ECI segment (ISO‑8859‑7), and plain "LMN"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier(); // Add FNC1
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, string.Empty); // Add ECI with empty data (only identifier)
        textBuilder.AddPlainCodetext("LMN"); // Append plain text
        string codetext = textBuilder.GetExtendedCodetext();

        // Create generator for DotCode with the built codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Configure DotCode specific parameters
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Save barcode as PNG
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform user of the saved file location
        Console.WriteLine($"Barcode saved to: {outPath}");
    }
}