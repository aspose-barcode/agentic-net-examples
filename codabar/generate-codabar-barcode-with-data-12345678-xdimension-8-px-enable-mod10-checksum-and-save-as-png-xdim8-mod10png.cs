// Title: Generate Codabar barcode with XDimension 8px and Mod10 checksum
// Description: Demonstrates creating a Codabar barcode with specific data, setting the X‑dimension to 8 pixels, enabling a Mod10 checksum, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, checksum settings, and symbology‑specific options using the BarcodeGenerator class. Typical use cases include generating machine‑readable labels for inventory, shipping, or point‑of‑sale systems where Codabar with Mod10 checksum is required. Developers often need to customize size, enable checksums, and export the barcode to common image formats.
// Prompt: Generate a Codabar barcode with data '12-34-56-78', XDimension 8 px, enable Mod10 checksum, and save as PNG 'xdim8_mod10.png'.
// Tags: codabar, barcode, generation, xdimension, checksum, mod10, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom XDimension and Mod10 checksum using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, saves to file, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputPath = "xdim8_mod10.png";

        // Initialize the barcode generator with Codabar symbology and the desired data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "12-34-56-78"))
        {
            // Set the XDimension (module width) to 8 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Specify that the Codabar checksum mode should use Mod10
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode file
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}