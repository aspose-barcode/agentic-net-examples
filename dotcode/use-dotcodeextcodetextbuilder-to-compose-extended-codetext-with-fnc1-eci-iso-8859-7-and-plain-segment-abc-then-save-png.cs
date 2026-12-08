// Title: Generate DotCode barcode with extended codetext (FNC1, ECI, plain segment) and save as PNG
// Description: Demonstrates how to use DotCodeExtCodetextBuilder to create an extended codetext containing an FNC1 identifier, an ECI segment for ISO‑8859‑7, and a plain text segment, then generate a DotCode barcode in Extended mode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on building extended codetext for DotCode symbology. It showcases key API classes such as DotCodeExtCodetextBuilder, BarcodeGenerator, and related encoding settings. Developers working with advanced barcode data structures, multi‑segment encoding, or international character sets will find this pattern useful for creating compliant DotCode barcodes.
// Prompt: Use DotCodeExtCodetextBuilder to compose extended codetext with FNC1, ECI ISO_8859_7, and plain segment 'ABC', then save PNG.
// Tags: dotcode, extended-codetext, fnc1, eci, png, aspose.barcode, barcode-generation, c#

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with extended codetext and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the extended codetext, configures the generator, and writes the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image.
        string outputPath = "dotcode_extended.png";

        // Build extended codetext with FNC1, ECI (ISO_8859_7), and a plain segment "ABC".
        DotCodeExtCodetextBuilder builder = new DotCodeExtCodetextBuilder();
        builder.AddFNC1FormatIdentifier();                                 // Add FNC1 identifier.
        builder.AddECICodetext(ECIEncodings.ISO_8859_7, "ΑΒΓ");               // Add ECI segment with Greek characters.
        builder.AddPlainCodetext("ABC");                                    // Add plain text segment.
        string codetext = builder.GetExtendedCodetext();                    // Retrieve the composed extended codetext.

        // Generate DotCode barcode in Extended mode using the composed codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            try
            {
                // Save the barcode image as PNG.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during generation or saving.
                Console.WriteLine($"Error generating barcode: {ex.Message}");
            }
        }
    }
}