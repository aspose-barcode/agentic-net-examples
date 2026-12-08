// Title: Generate Codabar barcode with custom XDimension and disabled checksum
// Description: Demonstrates how to create a Codabar barcode with specific data, set the X‑dimension to 7 px, turn off checksum calculation, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical tasks such as configuring barcode parameters like XDimension and checksum, and exporting to common image formats. Developers working with barcode creation, especially Codabar symbology, can reference this pattern for customizing appearance and validation settings.
// Prompt: Generate a Codabar barcode with data '12$34/56', XDimension 7 px, disable checksum, and save as PNG 'xdim7_no_checksum.png'.
// Tags: codabar, barcode generation, xdimension, checksum, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with custom XDimension and checksum settings,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "xdim7_no_checksum.png";

        // Initialize the barcode generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12$34/56"))
        {
            // Set the XDimension (module width) to 7 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Disable checksum calculation for Codabar.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}