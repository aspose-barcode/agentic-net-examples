// Title: Generate Aztec barcode with ECI mode and ISO-8859-7 encoding
// Description: Demonstrates creating an Aztec barcode using ECI mode with ISO_8859_7 character set, setting a custom aspect ratio, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Aztec symbology configuration. It showcases the use of BarcodeGenerator, EncodeTypes, and Aztec-specific parameters such as EncodeMode, ECIEncoding, and AspectRatio. Developers often need to generate Aztec codes with specific character encodings for multilingual data and control visual dimensions for scanning reliability.
// Prompt: Create Aztec barcode ECI mode with ISO_8859_7 encoding, AspectRatio 0.75, and save PNG.
// Tags: aztec, eci, iso_8859_7, aspectratio, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode in ECI mode with ISO‑8859‑7 encoding,
/// sets a custom aspect ratio, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Aztec_ECI.png");

        // Initialize the barcode generator for Aztec symbology with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set Aztec-specific parameters
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.ECI; // Enable ECI mode
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.ISO_8859_7; // Use ISO‑8859‑7 character set
            generator.Parameters.Barcode.Aztec.AspectRatio = 0.75f; // Adjust visual aspect ratio

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}