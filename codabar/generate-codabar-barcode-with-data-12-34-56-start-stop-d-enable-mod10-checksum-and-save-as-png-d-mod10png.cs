// Title: Generate Codabar barcode with Mod10 checksum and custom start/stop symbols
// Description: This example creates a Codabar barcode containing the data '12/34/56', sets the start and stop symbols to 'D', enables a Mod10 checksum, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Codabar. Typical use cases include creating printable barcodes for inventory, shipping, or point‑of‑sale systems where Codabar is required. Developers often need to configure checksum modes, start/stop symbols, and export the result to common image formats such as PNG.
// Prompt: Generate a Codabar barcode with data '12/34/56', start/stop D, enable Mod10 checksum, and save as PNG 'd_mod10.png'.
// Tags: codabar, checksum, mod10, png, aspose.barcode, barcode-generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with Mod10 checksum and custom start/stop symbols using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Output file name
        const string outputFile = "d_mod10.png";

        // Initialize the generator with Codabar symbology and the desired data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "12/34/56"))
        {
            // Enable checksum calculation and specify the Mod10 algorithm
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Configure start and stop symbols to 'D'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.D;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode image as a PNG file
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }
    }
}