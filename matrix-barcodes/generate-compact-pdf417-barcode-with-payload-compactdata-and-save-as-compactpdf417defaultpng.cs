// Title: Generate Compact PDF417 Barcode and Save as PNG
// Description: Demonstrates creating a compact PDF417 barcode with the payload "CompactData" and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure PDF417 parameters such as truncation to produce a compact barcode. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to create and export barcodes. Developers often need to generate compact PDF417 symbols for limited‑space applications like ID cards or mobile tickets, and this snippet shows the typical setup and saving process.
// Prompt: Generate a Compact PDF417 barcode with payload "CompactData" and save as CompactPdf417Default.png.
// Tags: pdf417, compact, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a compact PDF417 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompactPdf417Default.png");

        // Initialize the barcode generator with PDF417 symbology and the desired data payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "CompactData"))
        {
            // Enable truncation to produce a compact PDF417 barcode.
            generator.Parameters.Barcode.Pdf417.Truncate = true;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}