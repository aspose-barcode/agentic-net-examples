// Title: Generate PZN Barcode with Checksum and Save as PNG
// Description: Demonstrates creating a PZN (Pharmazentralnummer) barcode, enabling checksum calculation, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.PZN. Typical use cases include pharmaceutical product labeling where a PZN barcode with a checksum is required. Developers often need to configure barcode parameters such as checksum, symbology type, and output format before saving the image.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.PZN, supply numeric payload, and save the checksum‑generated barcode image.
// Tags: pzn,barcode,generation,checksum,png,aspose.barcode,encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PZN barcode with checksum enabled and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PZNBarcode.png");

        // Numeric payload for the PZN barcode (7 digits).
        string payload = "1234567";

        // Create a BarcodeGenerator for the PZN symbology with the given payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.PZN, payload))
        {
            // Explicitly set the barcode type (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.PZN;

            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}