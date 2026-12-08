// Title: Generate QR Code with ECI mode, custom aspect ratio, and Structured Append
// Description: Demonstrates creating a QR code using Aspose.BarCode, enabling ECI encoding, setting an aspect ratio of 1.5, configuring Structured Append with 10 symbols and sequence ID 4, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce QR codes with advanced settings such as ECI encoding, aspect ratio adjustment, and Structured Append. Typical use cases include multilingual QR codes, custom layout requirements, and splitting data across multiple QR symbols. Developers often need to configure these properties to meet specific scanning and presentation needs.
// Prompt: Create a BarcodeGenerator, set ECI mode, aspect ratio 1.5, StructuredAppend count 10 id 4, and save PNG.
// Tags: qr code, eci, aspect ratio, structured append, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR code with ECI encoding, a custom aspect ratio,
/// and Structured Append configuration, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates and configures the barcode generator,
    /// saves the QR code image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        const string outputPath = "qr_ecistructured.png";

        // Initialize the barcode generator for QR encoding with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Enable ECI (Extended Channel Interpretation) mode and set UTF-8 encoding.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Adjust the QR code's aspect ratio to 1.5 (width to height).
            generator.Parameters.Barcode.QR.AspectRatio = 1.5f;

            // Configure Structured Append to split data across 10 QR symbols,
            // with this symbol being the 4th in the sequence.
            generator.Parameters.Barcode.QR.StructuredAppend.TotalCount = 10;
            generator.Parameters.Barcode.QR.StructuredAppend.SequenceIndicator = 4;
            generator.Parameters.Barcode.QR.StructuredAppend.ParityByte = (byte)0;

            // Save the generated QR code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}