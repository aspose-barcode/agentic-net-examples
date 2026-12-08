// Title: Generate Codabar barcode with custom XDimension and disabled checksum
// Description: Demonstrates creating a Codabar barcode with data '12:34:56', setting XDimension to 3 px, disabling checksum, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Codabar. It shows typical steps such as configuring barcode parameters (XDimension, checksum), generating the image, and saving it in a common format. Developers working on labeling, inventory, or point‑of‑sale systems often need to programmatically create barcodes with specific visual and validation settings.
// Prompt: Generate a Codabar barcode with data '12:34:56', default start/stop, XDimension 3 px, disable checksum, and save as PNG 'default_xdim3.png'.
// Tags: codabar, barcode, generation, png, xdimension, checksum, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codabar barcode with custom XDimension and checksum settings,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "default_xdim3.png";

        // Create a BarcodeGenerator for Codabar with the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "12:34:56"))
        {
            // Set the XDimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Disable checksum calculation (use default start/stop characters).
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Default;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message to the console.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}