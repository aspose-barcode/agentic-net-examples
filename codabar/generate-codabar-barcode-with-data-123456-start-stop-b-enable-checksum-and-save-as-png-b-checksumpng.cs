// Title: Generate Codabar barcode with checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with start/stop symbols set to B, enabling checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as configuring barcode parameters (checksum, start/stop symbols) and exporting the result to a common image format. Developers working on labeling, inventory, or point‑of‑sale systems often need to generate barcodes programmatically, and this snippet provides a concise reference for those scenarios.
// Prompt: Generate a Codabar barcode with data '123456', start/stop B, enable checksum, and save as PNG 'b_checksum.png'.
// Tags: codabar, checksum, png, aspose.barcode, barcode-generation, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode with checksum enabled,
/// sets start/stop symbols to B, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "b_checksum.png";

        // Initialize the barcode generator with Codabar symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456"))
        {
            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Set the start and stop symbols to 'B' as required by the prompt.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Save the generated barcode image to a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}