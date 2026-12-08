// Title: Generate Codabar barcode without checksum and save as PNG
// Description: Demonstrates creating a Codabar barcode with start/stop symbols set to A, disabling checksum, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as configuring barcode parameters (start/stop symbols, checksum), and exporting the result to a common image format. Developers working with barcode creation, especially Codabar symbology, often need to customize these settings for inventory, library, or logistics applications.
// Prompt: Generate a Codabar barcode with data '123456', start/stop A, disable checksum, and save as PNG 'a_no_checksum.png'.
// Tags: codabar, barcode, generation, png, checksum, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode without a checksum and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "a_no_checksum.png";

        // Initialize the barcode generator with Codabar symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "123456"))
        {
            // Set the start symbol to 'A'.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;

            // Set the stop symbol to 'A'.
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Disable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}