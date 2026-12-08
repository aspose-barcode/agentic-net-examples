// Title: Generate QR Code with UTF-8 ECI and custom XDimension
// Description: Demonstrates creating a QR Code barcode with the payload "Mixed123", using ECI UTF-8 encoding and a 6‑pixel X‑dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure QR Code parameters such as EncodeMode, ECIEncoding, and XDimension. It showcases the use of BarcodeGenerator, EncodeTypes, QREncodeMode, and ECIEncodings classes, which developers commonly employ to produce QR Code barcodes with specific encoding and size requirements.
// Prompt: Generate a QR Code barcode with payload "Mixed123" ECI UTF8 encoding and XDimension 6 pixels, saving as QrMixedEciX6.png.
// Tags: qr code, eci encoding, xdimension, png output, aspose.barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating QR Code generation with ECI UTF-8 encoding and custom XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputPath = "QrMixedEciX6.png";

        // Create a BarcodeGenerator for QR Code with the specified payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Mixed123"))
        {
            // Set the X-dimension (module size) to 6 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Configure QR Code to use ECI (Extended Channel Interpretation) mode
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify UTF-8 as the ECI encoding
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the result path to the console
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}