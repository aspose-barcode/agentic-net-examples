// Title: Generate QR Code PNG with 300 DPI
// Description: Demonstrates creating a QR code using Aspose.BarCode and saving it as a high‑resolution PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as resolution and output format. It uses the BarcodeGenerator class with EncodeTypes.QR to produce QR codes, a common requirement for embedding data in printable media or digital assets. Developers often need to adjust DPI for print quality, making this pattern useful for generating scannable graphics at specific resolutions.
// Prompt: Generate a QR code and save it as a PNG file with 300 DPI resolution.
// Tags: qr, barcode, generation, png, resolution, 300dpi, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR code and saving it as a 300 DPI PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a QR code, sets resolution to 300 DPI, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "qr_300dpi.png");

        // Initialize the barcode generator for QR code with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set image resolution to 300 DPI for high‑quality printing
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR code saved to: {outputPath}");
    }
}