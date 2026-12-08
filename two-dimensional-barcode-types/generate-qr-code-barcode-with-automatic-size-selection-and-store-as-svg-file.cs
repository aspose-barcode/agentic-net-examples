// Title: Generate QR Code barcode and save as SVG with automatic size selection
// Description: Demonstrates creating a QR Code using Aspose.BarCode, letting the library choose optimal dimensions, and saving the result as an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce vector graphics. Typical use cases include embedding QR codes in web pages or documents where scalable SVG output is required. Developers often need to configure parameters such as XDimension while relying on automatic size selection for optimal readability.
// Prompt: Generate a QR Code barcode with automatic size selection and store as SVG file.
// Tags: qr code, barcode generation, svg output, aspose.barcode, automatic sizing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode and saving it as an SVG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code and writes it to a temporary SVG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output file
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the SVG output
        string outputPath = Path.Combine(outputDir, "QRCode.svg");

        // Initialize the barcode generator for QR Code with the desired data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Optional: set the module (pixel) size; the library will still auto‑select overall dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"QR Code saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during the save operation
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}