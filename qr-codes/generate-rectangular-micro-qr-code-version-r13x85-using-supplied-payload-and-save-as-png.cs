// Title: Generate Rectangular Micro QR Code (R13x77) and save as PNG
// Description: Demonstrates creating a rectangular Micro QR Code using Aspose.BarCode, configuring its version and module size, and exporting the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR code symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and QR code parameters such as RectMicroQrVersion and XDimension. Developers commonly use these APIs to embed compact machine-readable data in applications like product labeling, inventory tracking, and mobile scanning solutions.
// Prompt: Generate Rectangular Micro QR Code version R13x85 using the supplied payload and save as PNG.
// Tags: barcode, microqr, rectangular micro qr, png, aspose.barcode, generation, qr code

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Entry point for the Rectangular Micro QR Code generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a rectangular Micro QR Code with a specified payload, configures its version and module size, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode
        string payload = "Sample payload for Rectangular Micro QR Code";

        // Create a BarcodeGenerator for Rectangular Micro QR with the given payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, payload))
        {
            // Optional: set the size of each module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Specify the rectangular Micro QR version (nearest available version R13x77)
            generator.Parameters.Barcode.QR.RectMicroQrVersion = RectMicroQRVersion.R13x77;

            // Define the output file path and save the barcode as a PNG image
            string outputPath = "RectMicroQR_R13x77.png";
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the barcode image was saved
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
    }
}