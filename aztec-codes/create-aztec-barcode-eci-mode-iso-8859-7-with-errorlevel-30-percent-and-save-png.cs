// Title: Generate Aztec barcode with ECI ISO_8859_7 and 30% error correction
// Description: This example creates an Aztec barcode using ECI mode ISO‑8859‑7 encoding, sets a 30 % error correction level, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Aztec symbology. It showcases how to configure ECI encoding, adjust error correction level, and export the result in PNG format using the BarcodeGenerator class. Developers working with multi‑language data or needing robust Aztec barcodes can follow this pattern for similar use cases.
// Prompt: Create Aztec barcode ECI mode ISO_8859_7 with ErrorLevel 30 percent and save PNG.
// Tags: aztec, eci, iso_8859_7, error-correction, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with ECI encoding (ISO‑8859‑7) and a 30 % error correction level,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Aztec_ECI_ISO_8859_7.png");

        // The text to encode; includes Greek characters to demonstrate ISO‑8859‑7 support.
        string codeText = "ΑΒΓΔΕ";

        // Initialize the barcode generator for Aztec symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set the Aztec barcode to use ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.ECI;

            // Specify the ECI encoding as ISO‑8859‑7 (Greek).
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Configure the error correction level to 30 % (high redundancy).
            generator.Parameters.Barcode.Aztec.ErrorLevel = 30;

            // Save the generated barcode as a PNG image to the defined path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to {outputPath}");
    }
}