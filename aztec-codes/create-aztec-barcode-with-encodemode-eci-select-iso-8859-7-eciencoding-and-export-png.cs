// Title: Create Aztec barcode with ECI encoding and export as PNG
// Description: Demonstrates generating an Aztec barcode using ECI mode with ISO‑8859‑7 character set and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Aztec symbology and ECI (Extended Channel Interpretation) encoding. It shows how to configure EncodeMode, select an ECIEncoding, and export the result using the BarcodeGenerator class. Developers often need to produce Aztec codes for compact data storage or mobile scanning scenarios, requiring specific character set support.
// Prompt: Create an Aztec barcode with EncodeMode ECI, select ISO_8859_7 ECIEncoding, and export PNG.
// Tags: aztec, eci, iso_8859_7, png, barcode generation, aspose.barcode, encode mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an Aztec barcode with ECI encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Aztec_ECI.png");

        // Text to encode (Greek letters)
        string codeText = "ΑΒΓΔΕ";

        // Initialize the barcode generator for Aztec symbology with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set the Aztec encode mode to ECI (Extended Channel Interpretation)
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.ECI;

            // Choose ISO‑8859‑7 as the ECI encoding to support Greek characters
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}