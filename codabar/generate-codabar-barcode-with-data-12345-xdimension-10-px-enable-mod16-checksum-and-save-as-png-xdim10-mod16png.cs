// Title: Generate Codabar barcode with XDimension and Mod16 checksum
// Description: Demonstrates how to create a Codabar barcode, set the X‑dimension to 10 px, enable the Mod16 checksum, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as XDimension, checksum options, and start/stop symbols. Developers commonly need to produce printable barcodes with specific dimensions and checksum validation for inventory, shipping, or point‑of‑sale systems.
// Prompt: Generate a Codabar barcode with data '12345', XDimension 10 px, enable Mod16 checksum, and save as PNG 'xdim10_mod16.png'.
// Tags: codabar, barcode, generation, xdimension, checksum, png, aspose.barcodes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with specific settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "xdim10_mod16.png");

        // Initialize the barcode generator for Codabar symbology with start/stop characters.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "-12345-"))
        {
            // Set the X‑dimension (module width) to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Enable checksum calculation.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Choose Mod16 checksum mode for Codabar.
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Define start and stop symbols (both set to 'A' in this example).
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}