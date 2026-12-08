// Title: Generate Codabar barcode with custom start/stop symbols and save as PNG
// Description: This example creates a Codabar barcode containing the data '12:34+56', sets both start and stop symbols to 'D', and writes the image to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Codabar. Typical scenarios include creating machine‑readable labels for inventory, shipping, or point‑of‑sale systems. Developers often need to customize start/stop symbols, adjust symbology settings, and export the result to common image formats such as PNG.
// Prompt: Generate a Codabar barcode with data '12:34+56', start/stop symbols D, and save as PNG 'codabar_D.png'.
// Tags: codabar, barcode, generation, png, aspose.barcode, encode, start-stop symbols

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
    /// Entry point of the application. Creates the barcode, configures symbols, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "codabar_D.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12:34+56"))
        {
            // Set the start symbol to 'D'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.D;

            // Set the stop symbol to 'D'.
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}