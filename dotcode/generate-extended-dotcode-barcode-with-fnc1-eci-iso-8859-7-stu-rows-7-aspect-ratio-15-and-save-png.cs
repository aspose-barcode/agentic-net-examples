// Title: Generate Extended DotCode Barcode with FNC1 and ISO-8859-7 ECI
// Description: Demonstrates creating an Extended DotCode barcode that includes a FNC1 identifier and an ISO‑8859‑7 ECI segment for the text "STU", then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DotCode symbology in extended mode. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameter classes to embed function identifiers and ECI encodings. Developers often need to generate DotCode barcodes for logistics, inventory, or data matrix applications where extended data and specific character sets are required.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, 'STU', rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, extended, fnc1, eci, iso_8859_7, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Extended DotCode barcode with FNC1 and ISO‑8859‑7 ECI encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare the full output path for the generated PNG image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Build the extended codetext:
        // - Add the FNC1 format identifier.
        // - Append an ECI segment using ISO‑8859‑7 encoding for the text "STU".
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, "STU");
        string codetext = textBuilder.GetExtendedCodetext();

        try
        {
            // Initialize the barcode generator with DotCode symbology and the prepared codetext.
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
            {
                // Configure DotCode-specific parameters:
                // - Use Extended encode mode to support the extended codetext.
                // - Set the ECI encoding to ISO‑8859‑7 (Greek).
                // - Define the number of rows and the aspect ratio for the barcode matrix.
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;
                generator.Parameters.Barcode.DotCode.Rows = 7;
                generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}