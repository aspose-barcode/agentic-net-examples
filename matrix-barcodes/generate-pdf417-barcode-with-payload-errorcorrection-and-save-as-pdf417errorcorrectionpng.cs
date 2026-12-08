// Title: Generate PDF417 barcode with error correction payload
// Description: Demonstrates creating a PDF417 barcode containing the text "ErrorCorrection" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417 to produce 2‑D barcodes. Typical use cases include encoding large data strings, document tracking, and secure data encoding where error correction is required. Developers often need to configure the generator, specify the symbology, and save the result in common image formats.
// Prompt: Generate a PDF417 barcode with payload "ErrorCorrection" and save as Pdf417ErrorCorrection.png.
// Tags: pdf417, barcode, generation, png, aspose.barcode, encode, errorcorrection

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator for PDF417,
    /// encodes the text "ErrorCorrection", and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputFile = "Pdf417ErrorCorrection.png";

        // Initialize the barcode generator with PDF417 symbology and the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "ErrorCorrection"))
        {
            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}