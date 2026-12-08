// Title: Generate Codabar barcode with checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode containing a long numeric string, enabling checksum verification, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as start/stop symbols and checksum for Codabar symbology. Developers use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcodes for labeling, inventory, and point‑of‑sale applications.
// Prompt: Generate a Codabar barcode with long numeric data, enable checksum, and save as PNG 'checksum_enabled.png'.
// Tags: codabar, checksum, png, aspose.barcode, barcode-generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with checksum enabled and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "checksum_enabled.png";

        // Long numeric data wrapped with start/stop symbols (A...A) as required by Codabar.
        string codeText = "A12345678901234567890A";

        // Create a BarcodeGenerator for Codabar symbology with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, codeText))
        {
            // Set the start symbol to 'A'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;

            // Set the stop symbol to 'A'.
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}