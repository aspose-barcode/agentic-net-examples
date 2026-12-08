// Title: Generate Codabar barcode with Mod16 checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with data "9876", enabling the Mod16 checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as checksum mode, start/stop symbols, and output format using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or point‑of‑sale systems where Codabar symbology and checksum validation are required. Developers often need to customize barcode settings and export images in various formats, making this a common reference for Aspose.BarCode API usage.
// Prompt: Generate a Codabar barcode with data '9876', enable Mod16 checksum, and save as PNG 'mod16_checksum.png'.
// Tags: codabar, checksum, mod16, png, aspnet, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with Mod16 checksum and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures checksum and symbols, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define output file name
        string outputPath = "mod16_checksum.png";

        // Initialize the generator with Codabar symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "9876"))
        {
            // Enable checksum (Mod16 is default, but set explicitly for clarity)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Set start and stop symbols (default is A, set explicitly)
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}