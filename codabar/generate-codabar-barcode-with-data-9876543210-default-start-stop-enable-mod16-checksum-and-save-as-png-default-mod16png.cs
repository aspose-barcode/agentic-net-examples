// Title: Generate Codabar barcode with Mod16 checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with data "9876543210", enabling the Mod16 checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with Codabar symbology. It shows setting barcode parameters such as checksum enablement and checksum mode, then exporting the result to a PNG image. Developers working with barcode creation for labeling, inventory, or point‑of‑sale systems often need to configure checksum options and output formats, and this snippet provides a concise reference.
// Prompt: Generate a Codabar barcode with data '9876543210', default start/stop, enable Mod16 checksum, and save as PNG 'default_mod16.png'.
// Tags: codabar, checksum, mod16, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with Mod16 checksum and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "default_mod16.png");

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "9876543210"))
        {
            // Enable checksum calculation (Mod16 is the default mode for Codabar).
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            // Explicitly set the checksum mode to Mod16 (optional, shown for clarity).
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codabar barcode saved to: {outputPath}");
    }
}