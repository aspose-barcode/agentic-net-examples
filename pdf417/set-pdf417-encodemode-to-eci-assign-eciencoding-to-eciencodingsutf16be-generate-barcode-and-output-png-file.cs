// Title: Generate PDF417 barcode with ECI encoding and save as PNG
// Description: Demonstrates configuring a PDF417 barcode to use ECI mode with UTF‑16BE encoding, then saving the generated image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with PDF417 symbology. It shows setting the EncodeMode to ECI, selecting an ECIEncoding (UTF16BE), and exporting the result. Developers working with international text, Unicode data, or custom encoding requirements commonly need these settings to ensure correct barcode representation across different systems.
// Prompt: Set PDF417 EncodeMode to ECI, assign ECIEncoding to ECIEncodings.UTF16BE, generate barcode, and output PNG file.
// Tags: pdf417, eci, encoding, png, aspose.barcode, barcode-generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PDF417 barcode using ECI encoding and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "pdf417_eci.png";

        // Create a BarcodeGenerator for PDF417 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text"))
        {
            // Set the PDF417 encode mode to ECI (Extended Channel Interpretation).
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI;

            // Specify the ECI encoding to UTF‑16BE.
            generator.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.UTF16BE;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}