// Title: Generate Codabar barcode with Mod10 checksum and custom XDimension
// Description: Demonstrates creating a Codabar barcode with data "123-45-67-89", setting the X‑dimension to 6 px, enabling Mod10 checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, checksum settings, and start/stop symbols using the BarcodeGenerator class. Typical use cases include generating machine‑readable labels for inventory, shipping, or point‑of‑sale systems where Codabar symbology and checksum validation are required. Developers often need to customize dimensions and checksum modes to meet scanner specifications.
// Prompt: Generate a Codabar barcode with data '123-45-67-89', XDimension 6 px, enable Mod10 checksum, and save as PNG 'xdim6_mod10.png'.
// Tags: codabar, checksum, mod10, xdimension, png, aspose.barcode, barcode-generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with Mod10 checksum and custom XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "xdim6_mod10.png";

        // Initialize the barcode generator with Codabar symbology and data (including start/stop symbols).
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "A123-45-67-89A"))
        {
            // Set the XDimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Enable checksum calculation.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Specify the checksum mode as Mod10 for Codabar.
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Define the start and stop symbols (both set to 'A' in this example).
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message to the console.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}