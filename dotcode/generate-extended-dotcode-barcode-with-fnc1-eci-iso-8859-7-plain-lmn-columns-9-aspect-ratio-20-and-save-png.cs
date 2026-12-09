// Title: Generate Extended DotCode barcode with FNC1 and ECI ISO-8859-7
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier, an ECI segment for ISO‑8859‑7, and plain text, then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology and extended encoding features. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameter classes to configure encode mode, columns, and aspect ratio. Developers often need such examples when integrating advanced barcode specifications, handling multiple data segments, and exporting images in common formats.
// Prompt: Generate an Extended DotCode barcode with FNC1, ECI ISO_8859_7, plain 'LMN', columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, extended, fnc1, eci, iso-8859-7, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating generation of an extended DotCode barcode with FNC1 and ECI encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the generator, and saves the barcode as PNG.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Build extended codetext: FNC1 identifier, ECI segment (ISO‑8859‑7) with "LMN", then plain "LMN"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, "LMN");
        textBuilder.AddPlainCodetext("LMN");
        string codetext = textBuilder.GetExtendedCodetext();

        // Create barcode generator for DotCode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Enable extended encoding mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            // Set number of columns and aspect ratio as required
            generator.Parameters.Barcode.DotCode.Columns = 9;
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}