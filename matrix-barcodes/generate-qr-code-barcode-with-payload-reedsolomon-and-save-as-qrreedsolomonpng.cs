// Title: Generate QR Code with ReedSolomon payload
// Description: Demonstrates creating a QR Code barcode containing the string "ReedSolomon" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code images. Typical use cases include encoding data for mobile scanning, product labeling, or authentication. Developers often need to set the payload, choose the symbology, and save the result in common image formats such as PNG, JPEG, or BMP.
// Prompt: Generate a QR Code barcode with payload "ReedSolomon" and save as QrReedSolomon.png.
// Tags: qr code, barcode generation, png output, aspose.barcode, encode types, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a specific payload and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the QR Code and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "QrReedSolomon.png";

        // Initialize the barcode generator for QR Code with the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "ReedSolomon"))
        {
            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}