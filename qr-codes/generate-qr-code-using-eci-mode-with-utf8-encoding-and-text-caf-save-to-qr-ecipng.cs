// Title: Generate QR Code with ECI UTF-8 Encoding using Aspose.BarCode
// Description: Demonstrates how to create a QR Code in ECI mode with UTF-8 encoding for the text "Café" and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and QR-specific parameters such as QREncodeMode and ECIEncodings. Developers often need to generate QR codes that support international characters, requiring ECI mode and proper character set selection. The snippet shows typical steps for configuring encoding, generating the barcode, and exporting it to a common image format.
// Prompt: Generate QR Code using ECI mode with UTF8 encoding and text "Café", save to "qr_eci.png".
// Tags: qr code, eci, utf8, barcode generation, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code using ECI mode with UTF-8 encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a QR code for the text "Café" and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "qr_eci.png";

        // Text to encode; includes a non‑ASCII character to demonstrate UTF‑8 handling.
        const string codeText = "Café";

        // Initialize the barcode generator for QR code with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set QR code to use ECI mode, which allows specifying character encoding.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding to correctly represent the "é" character.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}