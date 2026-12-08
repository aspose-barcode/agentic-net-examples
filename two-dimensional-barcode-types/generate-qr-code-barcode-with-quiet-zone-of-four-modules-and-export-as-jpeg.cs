// Title: Generate QR Code with Custom Quiet Zone and Save as JPEG
// Description: This example creates a QR Code barcode, configures a quiet zone of four modules, and exports the result as a JPEG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.QR. It shows how to adjust XDimension, calculate a quiet zone, apply padding, and save the barcode in a common image format. Ideal for developers needing to embed QR codes in applications, websites, or printed materials where precise module spacing is required.
// Prompt: Generate a QR Code barcode with quiet zone of four modules and export as JPEG.
// Tags: qr code, quiet zone, jpeg, generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code with a custom quiet zone and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_quietzone.jpg");

        // Initialize the barcode generator for QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the size of a single QR module (X dimension) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Calculate the quiet zone size: four modules * module size.
            float quietZone = 4f * generator.Parameters.Barcode.XDimension.Pixels;

            // Apply the calculated quiet zone as padding on all sides.
            generator.Parameters.Barcode.Padding.Left.Pixels = quietZone;
            generator.Parameters.Barcode.Padding.Right.Pixels = quietZone;
            generator.Parameters.Barcode.Padding.Top.Pixels = quietZone;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = quietZone;

            // Save the generated QR Code as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved QR Code image.
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}