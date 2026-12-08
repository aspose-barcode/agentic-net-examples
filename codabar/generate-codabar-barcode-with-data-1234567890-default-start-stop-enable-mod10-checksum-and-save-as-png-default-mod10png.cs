// Title: Generate Codabar barcode with Mod10 checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode using Aspose.BarCode, enabling Mod10 checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as checksum settings for Codabar symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and CodabarChecksumMode classes, which are commonly needed when developers need to produce machine-readable barcodes with specific validation rules for inventory, shipping, or point‑of‑sale applications.
// Prompt: Generate a Codabar barcode with data '1234567890', default start/stop, enable Mod10 checksum, and save as PNG 'default_mod10.png'.
// Tags: codabar, checksum, mod10, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating Codabar barcode generation with Mod10 checksum using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it as PNG, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Output file name
        const string outputFile = "default_mod10.png";

        // Create a barcode generator for Codabar with the specified data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "1234567890"))
        {
            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set checksum mode to Mod10 for Codabar
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}