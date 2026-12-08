// Title: Generate and Rotate QR Code Barcode
// Description: This example creates a QR Code barcode containing the text "Hello Aspose", rotates it 180 degrees for an upside‑down display, and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.QR. Shows how to apply a rotation angle via the Parameters.RotationAngle property and save the result with BarCodeImageFormat. Useful for developers needing custom orientation of barcodes for printing, signage, or UI overlays.
// Prompt: Generate QR Code barcode and rotate barcode 180 degrees for upside‑down display.
// Tags: qr code, barcode generation, rotation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code, rotates it 180 degrees, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QRCodeRotated.png");

        // Create a BarcodeGenerator for QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            // Rotate the generated barcode 180 degrees for upside‑down display.
            generator.Parameters.RotationAngle = 180f;

            // Save the rotated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR Code image.
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}