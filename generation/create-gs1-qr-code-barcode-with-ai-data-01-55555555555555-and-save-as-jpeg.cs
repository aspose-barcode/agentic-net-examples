// Title: Generate GS1 QR Code and Save as JPEG
// Description: Demonstrates creating a GS1 QR Code barcode with AI data "(01)55555555555555" and saving it as a JPEG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce GS1 QR Code symbols for product identification and inventory management. Developers commonly use these APIs to embed AI (Application Identifier) data in QR codes for retail, logistics, and compliance scenarios.
// Prompt: Create a GS1 QR Code barcode with AI data "(01)55555555555555" and save as JPEG.
// Tags: gs1qr,qr code,barcode generation,jpeg,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR Code barcode with AI data and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting JPEG file.
        string outputPath = Path.Combine(outputDir, "GS1QR.jpeg");

        // Initialize the barcode generator for GS1 QR Code with the specified AI data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)55555555555555"))
        {
            // Adjust the X-dimension (module size) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 QR Code saved to: {outputPath}");
    }
}