// Title: Generate QR Code with mask pattern three and save as BMP
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode, applying the default mask (since explicit mask selection is not exposed), and exporting the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR Code creation and image export. It showcases the use of the BarcodeGenerator class with EncodeTypes.QR, saving to BarCodeImageFormat.Bmp, and typical file path handling. Developers often need to generate QR codes for product labeling, marketing, or data encoding and export them in various image formats for integration into applications.
// Prompt: Generate a QR Code barcode with mask pattern three applied and export as BMP.
// Tags: qr code, barcode generation, bmp output, aspose.barcode, mask pattern

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a QR Code and saves it to a BMP file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output BMP file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "qr_mask3.bmp");

        // Initialize the barcode generator for QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Note: QR mask pattern selection is not exposed in the Aspose.BarCode API;
            // the encoder automatically selects the optimal mask.
            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}