// Title: Generate PZN Barcode with Ignored Checksum and Save as PNG
// Description: Demonstrates how to generate a PZN (Pharmazentralnummer) barcode, supply a checksum digit that is ignored, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class together with EncodeTypes to create a specific symbology, configure checksum handling via Parameters.Barcode.IsChecksumEnabled, and export the result with Save. Developers working with pharmaceutical labeling, inventory systems, or any application that requires PZN barcodes can use this pattern to control checksum behavior and produce image files.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.PZN, provide a checksum digit that will be ignored, and save the barcode image.
// Tags: pzn,barcode,generation,checksum,ignore,png,aspose.barcode,aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PZN barcode, disables checksum calculation, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "PZNBarcode.png");

        // Create a BarcodeGenerator for the PZN symbology with an initial code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.PZN, "1234567"))
        {
            // Explicitly set the symbology (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.PZN;

            // Provide a code text that includes a checksum digit (the last digit).
            generator.CodeText = "12345678";

            // Disable automatic checksum calculation so the supplied checksum digit is ignored.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}