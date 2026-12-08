// Title: Read BMP Code128 Barcode with Unicode Detection and Save Result
// Description: Demonstrates generating a Code128 barcode as a BMP image, enabling Unicode detection during recognition, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, highlighting Unicode detection capabilities. Typical scenarios include creating barcode images for inventory, scanning them in applications, and handling international character sets. Developers often need to generate barcodes, read them from various image formats, and process the decoded data programmatically.
// Prompt: Read a BMP Code128 barcode with Unicode detection enabled and save decoded Unicode text to a file.
// Tags: code128, barcode, unicode, bmp, generation, recognition, file-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 BMP barcode, reads it with Unicode detection,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and saves decoded text.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define temporary directory and file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "code128.bmp");
        string outputPath = Path.Combine(tempDir, "decoded.txt");

        // Generate a Code128 barcode image (BMP)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Optional: set module size (X dimension) to improve readability
            generator.Parameters.Barcode.XDimension.Point = 2f;
            // Save the generated barcode as a BMP file
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify the image exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read the barcode with Unicode detection enabled
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Enable automatic detection of encoded Unicode characters
            reader.BarcodeSettings.DetectEncoding = true;

            // Iterate through all detected barcodes (single in this case)
            foreach (var result in reader.ReadBarCodes())
            {
                // Save the decoded text to a file
                File.WriteAllText(outputPath, result.CodeText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
        }
    }
}