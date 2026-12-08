// Title: Generate Codabar barcode with Mod10 checksum and save as PNG
// Description: This example creates a Codabar barcode containing the data '123456', enables the Mod10 checksum, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Codabar. It shows how to configure checksum settings, select start/stop symbols, and export the result to a PNG image. Ideal for developers needing to produce machine-readable Codabar symbols for inventory, shipping, or point‑of‑sale applications.
// Prompt: Generate a Codabar barcode with data '123456', enable Mod10 checksum, and save as PNG 'mod10_checksum.png'.
// Tags: codabar, checksum, mod10, png, aspose.barcode, barcode-generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with a Mod10 checksum and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "mod10_checksum.png";

        // Create a BarcodeGenerator for Codabar with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456"))
        {
            // Enable checksum calculation.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set the checksum mode to Mod10 for Codabar.
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Specify start and stop symbols (both set to 'A' in this example).
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}