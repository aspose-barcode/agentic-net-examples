// Title: Generate QR Code with custom module size and save as PNG
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode, setting a manual module size of 4 pixels, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for QR Code symbology. It shows typical usage of the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat for image output. Developers often need to customize module size for QR codes to meet specific scanning requirements or visual design constraints.
// Prompt: Generate a QR Code barcode with manual module size of 4 pixels and export as PNG.
// Tags: qr code, barcode generation, xdimension, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a custom module size and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates QR Code, and saves it.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the PNG image to be saved
        string outputPath = Path.Combine(outputDir, "qr_code.png");

        // Initialize the barcode generator for QR Code symbology with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the module (XDimension) size to 4 pixels manually
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR Code image to the console
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}