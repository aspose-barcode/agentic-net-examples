// Title: Generate Codabar barcode without checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with custom start/stop symbols, disabling checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codabar symbology using the BarcodeGenerator class. It shows setting start/stop symbols, toggling checksum calculation, and exporting the result to a PNG image—common tasks when integrating barcode creation into .NET applications for inventory, shipping, or point‑of‑sale systems.
// Prompt: Generate a Codabar barcode with data '12345+6789', start/stop C, disable checksum, and save as PNG 'c_no_checksum.png'.
// Tags: codabar, barcode generation, checksum, png, aspose.barcode, .net

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode without checksum and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures Codabar parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Output file name
        const string outputPath = "c_no_checksum.png";

        // Initialize generator with Codabar symbology and data including start/stop characters
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "C12345+6789C"))
        {
            // Disable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Set start and stop symbols to 'C'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}