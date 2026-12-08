// Title: Generate QR Code and Save as PNG
// Description: Demonstrates creating a QR Code barcode with a text payload and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code images. Typical use cases include encoding URLs, contact information, or arbitrary text for mobile scanning. Developers often need to generate barcode images programmatically for reports, tickets, or packaging, and this snippet shows the basic steps to create and save a QR Code.
// Prompt: Generate a QR Code barcode with payload "Sample Text" and save as QrDefault.png.
// Tags: qr code, barcode generation, png output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a QR Code with the text "Sample Text" and writes it to QrDefault.png.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputFile = "QrDefault.png";

        // Initialize the barcode generator for QR Code with the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            // Save the generated barcode image in PNG format.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR Code saved to {Path.GetFullPath(outputFile)}");
    }
}