// Title: Create Aztec barcode with Unicode text and save as PNG
// Description: Generates an Aztec barcode containing the Russian word “Привет” using UTF‑8 encoding and writes it to a PNG file.
// Category-Description: This example demonstrates barcode generation using the Aspose.BarCode library, focusing on the Aztec symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure encoding mode, ECI settings, and image dimensions—common tasks when creating machine‑readable codes for packaging, inventory, or mobile applications. Developers often need to embed Unicode data, adjust module size, and export the result in standard image formats such as PNG.
// Prompt: Create an Aztec barcode with Unicode "Привет" using UTF-8 and save as PNG.
// Tags: aztec, barcode, generation, png, utf-8, unicode, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an Aztec barcode with Unicode text and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "aztec.png";

        // Initialize the barcode generator for Aztec symbology with empty initial text
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, ""))
        {
            // Set the Unicode text "Привет" using UTF-8 encoding
            generator.SetCodeText("Привет", Encoding.UTF8);

            // Configure Aztec-specific parameters: automatic encode mode and UTF-8 ECI encoding
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.Auto;
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.UTF8;

            // Optional: define the module (pixel) size for the barcode
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved image for verification
        Console.WriteLine($"Aztec barcode saved to {Path.GetFullPath(outputPath)}");
    }
}