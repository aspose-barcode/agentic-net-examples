// Title: Generate QR Code with Green Background and Black Bars
// Description: Demonstrates creating a QR code using Aspose.BarCode, setting a green background and black foreground, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure visual properties of a barcode. It uses the BarcodeGenerator class with EncodeTypes to define the symbology, and BarCodeImageFormat for output. Developers commonly need to customize colors, sizes, and formats when integrating barcodes into applications, making this a typical use case for generating QR codes with specific styling.
// Prompt: Create a QR code with a green background and black bars, then save as PNG.
// Tags: qr code, barcode generation, background color, foreground color, png output, aspose.barcode, aspose.drawing, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR code with a green background and black bars,
/// then saves the image as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_green_background.png");

        // Create a BarcodeGenerator for QR code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the background color of the barcode image to green.
            generator.Parameters.BackColor = Color.Green;

            // Set the foreground (bar) color of the QR code to black.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the generated QR code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}