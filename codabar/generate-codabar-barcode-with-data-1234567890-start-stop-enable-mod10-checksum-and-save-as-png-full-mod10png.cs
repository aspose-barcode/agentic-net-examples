// Title: Generate Codabar barcode with Mod10 checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with start/stop symbols set to A, enabling a Mod10 checksum, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as configuring barcode parameters (start/stop symbols, checksum settings) and exporting the barcode to a common image format. Developers creating labels, tickets, or inventory tags often need these operations to produce machine‑readable barcodes programmatically.
// Prompt: Generate a Codabar barcode with data '1234567890', start/stop A, enable Mod10 checksum, and save as PNG 'full_A_mod10.png'.
// Tags: codabar, barcode, checksum, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with Mod10 checksum and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "full_A_mod10.png";

        // Initialize the barcode generator with Codabar symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "1234567890"))
        {
            // Set the start and stop symbols to 'A'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Enable checksum calculation.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Specify that the checksum mode should use Mod10 algorithm.
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}