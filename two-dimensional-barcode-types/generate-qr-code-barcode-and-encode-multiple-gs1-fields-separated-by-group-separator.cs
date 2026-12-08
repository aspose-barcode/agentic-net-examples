// Title: Generate GS1 QR Code with Multiple Application Identifiers
// Description: Demonstrates how to create a GS1 QR Code barcode containing several GS1 Application Identifier fields and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1QR. It shows how to encode multiple GS1 fields, set barcode parameters such as module size, and export the result to an image file. Developers working with GS1 standards, QR codes, or needing to generate barcode images programmatically can reference this pattern.
// Prompt: Generate QR Code barcode and encode multiple GS1 fields separated by group separator.
// Tags: qr code, gs1, barcode, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR Code containing multiple GS1 Application Identifier fields
/// and saves the barcode image to a temporary PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares GS1 data, configures the barcode generator,
    /// and writes the resulting QR Code image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare GS1 code text with multiple Application Identifiers (AI)
        // (01) – GTIN, (21) – Serial number, (30) – Quantity
        string gs1CodeText = "(01)00123456789012(21)ABC123(30)9876";

        // Define the output file path in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "Gs1QrCode.png");

        // Create a BarcodeGenerator for GS1 QR Code using the prepared text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, gs1CodeText))
        {
            // Optional: set the module (pixel) size of the QR Code for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}