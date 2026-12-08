// Title: Generate Codabar barcode without checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with start/stop symbol C, disabling checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as setting start/stop symbols, configuring checksum behavior, and exporting the result to a common image format. Developers working with barcode creation for retail, logistics, or inventory systems often need these operations to produce compliant Codabar symbols.
// Prompt: Generate a Codabar barcode with data '987654', start/stop C, disable checksum, and save as PNG 'c_no_checksum.png'.
// Tags: codabar, barcode, generation, png, checksum, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating a Codabar barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures symbols, disables checksum, saves to file, and writes confirmation to console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and format.
        string outputPath = "c_no_checksum.png";

        // Initialize the barcode generator with Codabar symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "987654"))
        {
            // Set the start and stop symbols to 'C'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.C;

            // Disable checksum calculation for this barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}