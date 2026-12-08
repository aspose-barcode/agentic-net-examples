// Title: Generate Aztec Barcode and Save as PNG
// Description: This example creates an Aztec barcode with the numeric payload "1234567890" and saves it as a PNG image file.
// Category-Description: Demonstrates how to use Aspose.BarCode's generation API to encode data into an Aztec symbology. The example utilizes the EncodeTypes enumeration, BarcodeGenerator class, and BarCodeImageFormat to produce a raster image. Common scenarios include embedding machine-readable data in documents, packaging, or mobile applications where compact 2‑D barcodes are required.
// Prompt: Generate an Aztec barcode with payload "1234567890" and save as AztecNumeric.png.
// Tags: aztec, barcode, generation, png, aspose.barcode, encode, image, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecNumeric.png");

        // Initialize the barcode generator with Aztec symbology and the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "1234567890"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}