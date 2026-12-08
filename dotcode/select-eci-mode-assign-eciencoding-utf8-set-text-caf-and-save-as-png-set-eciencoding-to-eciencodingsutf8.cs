// Title: Generate QR Code with ECI UTF-8 Encoding and Save as PNG
// Description: Demonstrates how to create a QR code using ECI mode with UTF-8 encoding, set the text containing a non-ASCII character, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on QR code creation with Extended Channel Interpretation (ECI) support. It showcases key API classes such as BarcodeGenerator, EncodeTypes, QREncodeMode, and ECIEncodings. Typical use cases include encoding multilingual text or special characters in QR codes, where developers need to specify the character set to ensure correct decoding on various scanners.
// Prompt: Select ECI mode, assign ECIEncoding UTF8, set text 'Café', and save as PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: qr code, eci, utf8, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code using ECI mode with UTF-8 encoding
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_ecicode.png");

        // Create a BarcodeGenerator for a QR code with the text "Café".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Café"))
        {
            // Enable ECI (Extended Channel Interpretation) mode for the QR code.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;

            // Set the ECI encoding to UTF-8 to correctly represent the accented character.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}