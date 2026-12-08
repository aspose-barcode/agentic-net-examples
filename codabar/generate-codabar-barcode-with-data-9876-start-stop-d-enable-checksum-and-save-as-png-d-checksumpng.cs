// Title: Generate Codabar barcode with checksum and custom start/stop symbols
// Description: Demonstrates creating a Codabar barcode containing the data "9876" with start/stop symbol D, enabling checksum, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as checksum, start/stop symbols, and image format using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or point‑of‑sale systems where Codabar is required. Developers often need to customize symbology settings and export the barcode to common image formats.
// Prompt: Generate a Codabar barcode with data '9876', start/stop D, enable checksum, and save as PNG 'd_checksum.png'.
// Tags: codabar, checksum, png, barcode generation, aspose.barcode, encode types, image export

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with checksum enabled and custom start/stop symbols,
/// then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures Codabar settings,
    /// and saves the resulting barcode image.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated PNG image
        const string outputFile = "d_checksum.png";

        // Initialize the generator with Codabar symbology and data including start/stop characters
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "D9876D"))
        {
            // Enable checksum calculation for the barcode
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set the start and stop symbols to 'D'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.D;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode as a PNG file
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }
    }
}