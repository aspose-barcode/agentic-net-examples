// Title: Generate QR Code and save as PNG with maximum compression
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode and saving it as a PNG image. The example illustrates how to produce a minimal‑size PNG file, noting that the compression level is managed internally by the library.
// Category-Description: This example belongs to the barcode generation and image export category of Aspose.BarCode. It showcases the use of BarcodeGenerator with EncodeTypes.QR, and the BarCodeImageFormat enumeration to produce raster images. Developers commonly use these APIs to embed QR codes in documents, web pages, or mobile apps, and often need to control output formats and file sizes for efficient storage and transmission.
// Prompt: Generate QR Code barcode and apply compression level 9 to PNG output for minimal file size.
// Tags: qr code, barcode generation, png, compression, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates QR Code generation and PNG output using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR Code with the text "Hello, World!" and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "qr.png");

        // Create a BarcodeGenerator for QR Code with the desired message
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello, World!"))
        {
            // Save the barcode as a PNG image.
            // Note: PNG compression level is handled internally; explicit setting is not exposed in the API.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}