// Title: Generate Aztec Barcode in Extended Mode with Plain Text and ECI Encoding
// Description: Demonstrates creating an Aztec barcode using Extended mode, embedding both plain text and an ECI-encoded Greek text, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Aztec symbology and extended codetext handling. It showcases the use of BarcodeGenerator, AztecExtCodetextBuilder, and related parameter classes to produce barcodes with mixed plain and ECI-encoded data, a common requirement for multilingual applications. Developers can adapt this pattern for other symbologies that support extended encoding.
// Prompt: Create Aztec barcode Extended mode embedding plain text and ECI control words, then save PNG.
// Tags: aztec,barcode,generation,extended mode,eci,plain text,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Aztec barcode in Extended mode,
/// embedding both plain text and ECI-encoded Greek text, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the extended codetext, configures the barcode generator,
    /// and writes the resulting image to a temporary directory.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AztecExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        string outputPath = Path.Combine(outputDir, "AztecExtended.png");

        // --------------------------------------------------------------------
        // Build the extended codetext: combine plain text with an ECI segment
        // --------------------------------------------------------------------
        AztecExtCodetextBuilder builder = new AztecExtCodetextBuilder();
        builder.AddPlainCodetext("Plain text part");
        builder.AddECICodetext(ECIEncodings.ISO_8859_7, "Ελληνικό κείμενο");
        string extendedCodetext = builder.GetExtendedCodetext();

        // --------------------------------------------------------------------
        // Generate the Aztec barcode using the extended codetext
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, extendedCodetext))
        {
            // Set the Aztec encode mode to Extended to support mixed codetext
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.Extended;

            // Optional: adjust the size of each module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}