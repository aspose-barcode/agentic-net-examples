// Title: Generate Codabar barcode with checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with start/stop symbols C, enabling checksum, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Codabar-specific parameters such as start/stop symbols and checksum using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or point‑of‑sale systems where Codabar is required. Developers often need to set symbology options and export the barcode image in common formats like PNG.
// Prompt: Generate a Codabar barcode with data '1234567890', start/stop C, enable checksum, and save as PNG 'c_checksum.png'.
// Tags: codabar, barcode, generation, checksum, png, aspose.barcode, encode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with checksum and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = "c_checksum.png";

        // Initialize the barcode generator with Codabar symbology and the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "1234567890"))
        {
            // Set the start symbol to 'C'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;

            // Set the stop symbol to 'C'
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

            // Enable checksum calculation for the Codabar barcode
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode as a PNG file at the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message with the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}