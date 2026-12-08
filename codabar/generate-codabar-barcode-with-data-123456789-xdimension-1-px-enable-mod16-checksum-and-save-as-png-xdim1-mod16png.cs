// Title: Generate Codabar barcode with Mod16 checksum and 1‑pixel XDimension
// Description: Demonstrates creating a Codabar barcode with data "123-45-67-89", setting the X‑dimension to 1 pixel, enabling the Mod16 checksum, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, checksum settings, and specific symbology options (Codabar). It uses the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and CodabarChecksumMode. Developers often need to generate barcodes with precise sizing and checksum validation for inventory, shipping, or point‑of‑sale systems.
// Prompt: Generate a Codabar barcode with data '123-45-67-89', XDimension 1 px, enable Mod16 checksum, and save as PNG 'xdim1_mod16.png'.
// Tags: codabar, checksum, xdimension, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with a Mod16 checksum and 1‑pixel XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Creates and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputPath = "xdim1_mod16.png";

        // Initialize the barcode generator with Codabar symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "123-45-67-89"))
        {
            // Set the XDimension (module width) to 1 pixel
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Specify the Codabar checksum mode as Mod16
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode file
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}