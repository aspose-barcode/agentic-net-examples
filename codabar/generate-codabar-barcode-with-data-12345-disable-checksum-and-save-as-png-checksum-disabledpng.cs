// Title: Generate Codabar barcode without checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with data '12345', disabling the checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as configuring barcode parameters (checksum, start/stop symbols) and exporting the result to a PNG image. Developers working with barcode creation, especially Codabar symbology, can reference this pattern for custom barcode generation tasks.
// Prompt: Generate a Codabar barcode with data '12345', disable checksum, and save as PNG 'checksum_disabled.png'.
// Tags: codabar, barcode, generation, checksum, png, aspose.barcode, encode-types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode, disables its checksum,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputPath = "checksum_disabled.png";

        // Initialize the barcode generator with Codabar symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            // Disable the checksum calculation for Codabar
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Set required start and stop symbols for Codabar (using 'A' as both)
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Codabar barcode saved to {outputPath}");
    }
}