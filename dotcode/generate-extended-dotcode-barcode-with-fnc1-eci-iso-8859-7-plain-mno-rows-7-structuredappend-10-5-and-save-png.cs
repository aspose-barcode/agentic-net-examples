// Title: Generate Extended DotCode barcode with FNC1, ISO-8859-7 ECI, and Structured Append
// Description: Demonstrates creating an Extended DotCode barcode that includes FNC1, an ISO‑8859‑7 ECI segment, plain text "MNO", 7 rows, and Structured Append (10 total, index 5), then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology and advanced encoding features such as Extended mode, FNC1, ECI, and Structured Append. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameter classes, which developers commonly need when creating high‑density 2‑D barcodes for data‑rich applications.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, plain 'MNO', rows 7, StructuredAppend 10/5, and save PNG.
// Tags: dotcode, extended, png, barcodegenerator, dotcodeextcodetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Extended DotCode barcode with FNC1, ISO‑8859‑7 ECI, and Structured Append, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Build extended codetext with FNC1 and ECI (ISO_8859_7) for plain text "MNO"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();                     // Insert FNC1 format identifier
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, "MNO"); // Add ECI segment with ISO‑8859‑7 encoding
        string extendedCodetext = textBuilder.GetExtendedCodetext();

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Generate the DotCode barcode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodetext))
        {
            // Configure DotCode specific parameters
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended; // Use Extended mode
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;   // Explicit ECI encoding
            generator.Parameters.Barcode.DotCode.Rows = 7;                               // Set number of rows
            // Structured Append: total of 10 barcodes, this is barcode #5
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 10;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 5;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}