// Title: Read BMP Code128 barcode while preserving FNC symbols and save decoded text
// Description: Demonstrates generating a Code128 barcode, reading it from a BMP image without stripping FNC symbols, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include automated data capture from images, preserving special function characters (FNC) in Code128, and persisting results to storage. Developers often need to control symbol stripping, handle multiple barcodes per image, and integrate barcode processing into file‑based workflows.
// Prompt: Read a BMP Code128 barcode, retain FNC symbols, and save decoded text to a file.
// Tags: code128, barcode, read, bmp, fnc, aspose.barcode, file-output, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode, reads it from a BMP file while keeping FNC symbols,
/// and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the barcode image and output file.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the decoded text output.
        string barcodePath = Path.Combine(tempFolder, "code128.bmp");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Code128 barcode with sample text and save it as a BMP image.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode module size.
            generator.Save(barcodePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Initialize a barcode reader for Code128, configured to retain FNC symbols.
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Prevent automatic stripping of FNC characters from the decoded result.
            reader.BarcodeSettings.StripFNC = false;

            // Read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Concatenate decoded texts from all detected barcodes.
            string decodedText = string.Empty;
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                decodedText += result.CodeText + Environment.NewLine;
            }

            // Write the combined decoded text to the output file.
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine("Decoded text saved to: " + outputPath);
        }
    }
}