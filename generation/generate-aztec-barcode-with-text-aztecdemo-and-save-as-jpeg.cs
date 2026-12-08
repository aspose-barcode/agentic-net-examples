// Title: Generate Aztec barcode and save as JPEG
// Description: Demonstrates creating an Aztec barcode with the text "AztecDemo" and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use the BarcodeGenerator class with EncodeTypes.Aztec to produce 2‑D barcodes. Typical use cases include encoding data for mobile scanning, ticketing, or secure information embedding. Developers often need to configure barcode dimensions and export the result to common image formats such as JPEG, PNG, or BMP.
// Prompt: Generate an Aztec barcode with text "AztecDemo" and save as JPEG.
// Tags: aztec, barcode, generation, jpeg, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode and saving it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path where the JPEG file will be saved
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecDemo.jpg");

        // Initialize the barcode generator with Aztec symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "AztecDemo"))
        {
            // Configure the barcode's X dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a JPEG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}