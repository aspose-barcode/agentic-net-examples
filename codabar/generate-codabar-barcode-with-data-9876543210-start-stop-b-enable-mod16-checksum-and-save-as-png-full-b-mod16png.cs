// Title: Generate Codabar barcode with Mod16 checksum and B start/stop symbols
// Description: Demonstrates creating a Codabar barcode with data '9876543210', enabling Mod16 checksum, using start/stop symbol B, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codabar-specific parameters such as checksum mode and start/stop symbols using the BarcodeGenerator class. Developers commonly use these APIs to produce machine‑readable barcodes for inventory, shipping, and point‑of‑sale applications, customizing symbology settings to meet industry standards.
// Prompt: Generate a Codabar barcode with data '9876543210', start/stop B, enable Mod16 checksum, and save as PNG 'full_B_mod16.png'.
// Tags: codabar, checksum, mod16, startstop, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with specific settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates and configures a BarcodeGenerator, then saves the barcode.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "full_B_mod16.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "9876543210"))
        {
            // Enable checksum calculation.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set the checksum mode to Mod16, which is specific to Codabar.
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Configure start and stop symbols to 'B'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}