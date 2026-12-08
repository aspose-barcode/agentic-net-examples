// Title: Generate Aztec barcode with 5% error correction and save as PNG
// Description: This example creates an Aztec barcode with a 5 % error‑correction level using Aspose.BarCode, then saves the image as a PNG file.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode's BarcodeGenerator class. The example focuses on the Aztec symbology, configuring its ErrorLevel property, and exporting the result to a PNG image. Developers working with mobile ticketing, secure data encoding, or compact 2‑D barcodes often need to adjust error correction and output formats, making this pattern a common starting point for such scenarios.
// Prompt: Generate Aztec barcode with ErrorLevel set to 5 percent, default SymbolMode, and output PNG.
// Tags: aztec, barcode, generation, error-correction, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate an Aztec barcode with a specific error correction level
/// and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures error correction,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Output file name and the text to encode
        const string outputFile = "AztecErrorLevel5.png";
        const string codeText = "Sample Aztec Barcode";

        // Initialize the generator for Aztec symbology with the provided text
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set error correction level to 5%
            generator.Parameters.Barcode.Aztec.ErrorLevel = 5;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Aztec barcode saved to {outputFile}");
    }
}