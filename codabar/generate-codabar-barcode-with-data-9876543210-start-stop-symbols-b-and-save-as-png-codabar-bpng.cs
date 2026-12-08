// Title: Generate Codabar barcode with start/stop symbols B and save as PNG
// Description: This example creates a Codabar barcode containing the data '9876543210', sets both start and stop symbols to 'B', and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Codabar. Typical scenarios include creating machine‑readable labels for inventory, shipping, or point‑of‑sale systems. Developers often need to configure symbology‑specific options such as start/stop symbols and export the result in common image formats like PNG.
// Prompt: Generate a Codabar barcode with data '9876543210', start/stop symbols B, and save as PNG 'codabar_B.png'.
// Tags: codabar, barcode, generation, png, aspose.barcode, encode-types, start-stop-symbols

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with specific start/stop symbols
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures symbols, and writes the file.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "codabar_B.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "9876543210"))
        {
            // Set the start symbol to 'B'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;

            // Set the stop symbol to 'B'.
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}