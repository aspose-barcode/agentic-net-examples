// Title: Generate Codabar barcode with start/stop symbols and checksum
// Description: Demonstrates creating a Codabar barcode with custom start/stop symbols, enabling checksum, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical operations such as setting start/stop symbols, enabling checksum, and exporting the barcode to an image format. Developers working with barcode creation, especially Codabar symbology, can reference this pattern for quick implementation.
// Prompt: Generate a Codabar barcode with data '12:34+56', start/stop B, enable checksum, and save as PNG 'b_full.png'.
// Tags: codabar, barcode, generation, png, checksum, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode with specific start/stop symbols,
/// enables checksum calculation, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name and format.
        string outputPath = "b_full.png";

        // Initialize the barcode generator with Codabar symbology and the desired data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12:34+56"))
        {
            // Set the start and stop symbols to 'B' as required by the example.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Enable checksum calculation for the Codabar barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Render the barcode and save it to the specified PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message to the console.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}