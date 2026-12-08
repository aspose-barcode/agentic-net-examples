// Title: Generate an Extended DotCode barcode with FNC1, plain text, and reader initialization
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier and the plain string "RST", enables the IsReaderInitialization flag, and saves the barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on the DotCode symbology in Extended mode. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameters such as EncodeMode and IsReaderInitialization. Developers commonly use these APIs to produce machine‑readable DotCode symbols for inventory, tracking, and data‑matrix‑like applications, and to control initialization behavior for scanners.
// Prompt: Generate an Extended DotCode barcode with FNC1 and plain 'RST', enable IsReaderInitialization, and save PNG.
// Tags: dotcode, extended, fnc1, barcode generation, png, aspose.barcode, readerinitialization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Extended DotCode barcode with FNC1 and plain text, enabling reader initialization, and saving it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the extended codetext, configures the generator, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedDotCode.png");

        // Build extended codetext that includes an FNC1 identifier followed by plain text "RST".
        DotCodeExtCodetextBuilder textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();          // Add the FNC1 format identifier.
        textBuilder.AddPlainCodetext("RST");            // Append the plain string.
        string codetext = textBuilder.GetExtendedCodetext(); // Retrieve the full extended codetext.

        // Create a barcode generator for the DotCode symbology using the extended codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Set the DotCode encoding mode to Extended.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Enable the IsReaderInitialization flag to allow scanner initialization.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}