// Title: Generate QR Code with Low Error Correction and Save as JPEG
// Description: Demonstrates creating a QR Code barcode with low error correction level and exporting it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure QR Code parameters such as error correction level, resolution, and anti-aliasing using the BarcodeGenerator class. Typical use cases include generating QR codes for URLs or product information and saving them in common image formats. Developers often need to customize QR Code settings and export the result for web or print usage.
/// Prompt: Generate a QR Code barcode with error correction level low and export as JPEG.
/// Tags: qr code, low error correction, jpeg, barcode generation, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with low error correction and saving it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates QR Code, and saves it.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting JPEG image
        string outputPath = Path.Combine(outputDir, "qr_low_error_correction.jpg");

        // Text to encode in the QR Code (e.g., a URL)
        string codeText = "https://example.com";

        // Initialize the barcode generator for QR Code with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the QR Code error correction level to low (Level L)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelL;

            // Define the image resolution (dots per inch)
            generator.Parameters.Resolution = 72f;

            // Disable anti-aliasing for sharper edges in the generated image
            generator.Parameters.UseAntiAlias = false;

            // Save the generated QR Code as a JPEG file at the specified path
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved QR Code image
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}