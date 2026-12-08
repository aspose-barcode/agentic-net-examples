// Title: Generate QR Code with UTF-8 ECI and custom XDimension
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode with ECI UTF‑8 encoding and an X‑dimension of 8 pixels, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR Code creation with advanced encoding options. It showcases the use of BarcodeGenerator, EncodeTypes, QREncodeMode, and ECIEncodings classes to configure QR Code parameters such as XDimension and ECI encoding. Developers often need to generate QR codes that support international character sets and precise module sizing for printing or display, making this pattern common in inventory, marketing, and data‑transfer applications.
// Prompt: Generate a QR Code barcode with ECI UTF8 encoding and XDimension 8 pixels, saving as QrEciX8.png.
// Tags: qr code, eci encoding, utf8, xdimension, png, aspose.barcode, barcode generation

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with UTF‑8 ECI encoding and a custom X‑dimension using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Creates and saves the QR Code image.
    /// </summary>
    static void Main()
    {
        // Output file name and the text to encode.
        const string outputFile = "QrEciX8.png";
        const string codeText = "Hello, World!";

        // Initialize the barcode generator for QR Code with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the module (X) dimension to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Configure QR Code to use ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputFile}");
    }
}