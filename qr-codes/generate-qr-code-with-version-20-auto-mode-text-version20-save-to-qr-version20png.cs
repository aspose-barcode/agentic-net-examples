// Title: Generate QR Code with specific version and auto mode
// Description: Demonstrates creating a QR Code with version 20 using Aspose.BarCode, saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure QR Code parameters such as version and error correction. It uses the BarcodeGenerator class together with EncodeTypes and QRVersion enums to produce a barcode image. Developers commonly use these APIs to create QR codes for product labeling, marketing, or data encoding scenarios.
// Prompt: Generate QR Code with version 20, Auto mode, text "Version20", save to "qr_version20.png".
// Tags: qr code, generation, png, aspose.barcode, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with version 20 and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR Code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "qr_version20.png";

        // Initialize the barcode generator with QR symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Version20"))
        {
            // Set the QR version to 20 (auto mode is the default behavior).
            generator.Parameters.Barcode.QR.Version = QRVersion.Version20;

            // Save the generated QR code as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR Code saved to {outputFile}");
    }
}