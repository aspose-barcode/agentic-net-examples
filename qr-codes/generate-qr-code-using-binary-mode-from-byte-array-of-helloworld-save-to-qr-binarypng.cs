// Title: Generate QR Code in Binary Mode from Byte Array
// Description: Demonstrates how to create a QR Code using binary encoding from a UTF‑8 byte array and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.QR, QREncodeMode.Binary, and BarCodeImageFormat.Png. Developers often need to encode raw binary data into QR codes for applications such as data transfer, authentication, or compact storage. The snippet illustrates typical steps: preparing data, configuring QR settings, and exporting the image.
// Prompt: Generate QR Code using Binary mode from byte array of "HelloWorld", save to "qr_binary.png".
// Tags: qr code, binary mode, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code from a byte array using binary encoding
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a QR code from the UTF‑8 bytes of "HelloWorld" and writes it to disk.
    /// </summary>
    static void Main()
    {
        try
        {
            // Convert the string "HelloWorld" to a UTF‑8 byte array.
            byte[] data = Encoding.UTF8.GetBytes("HelloWorld");

            // Determine the full path for the output PNG file in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_binary.png");

            // Initialize the barcode generator for QR code symbology.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR))
            {
                // Set the binary data as the code text for the QR code.
                generator.SetCodeText(data);

                // Configure the QR code to use binary encoding mode.
                generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Binary;

                // Save the generated QR code image as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the QR code image has been saved.
            Console.WriteLine($"QR code saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}