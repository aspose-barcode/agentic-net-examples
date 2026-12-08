// Title: Read PNG Code128 Barcode with Unicode Detection and Save Decoded Text
// Description: Demonstrates generating a Code128 barcode containing Unicode characters, reading it with encoding detection enabled, and writing the decoded Unicode text to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the DetectEncoding setting for automatic Unicode detection. Typical scenarios include processing internationalized product codes, inventory labels, or any barcode data that may contain non‑ASCII characters. Developers often need to generate barcodes with specific encodings and reliably extract the original text across different platforms.
// Prompt: Read a PNG Code128 barcode with Unicode detection enabled and save decoded Unicode text to a file.
// Tags: code128, barcode, unicode, read, generate, png, file, aspose.barcode, encoding detection

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a Code128 barcode with Unicode text,
/// reads it back with encoding detection, and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for the barcode image and output file.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated PNG image and the decoded text file.
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a sample Code128 barcode containing Unicode characters if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Unicodeテスト"))
            {
                // Explicitly set the barcode text using UTF-8 encoding.
                generator.SetCodeText("Unicodeテスト", Encoding.UTF8);
                // Save the barcode as a PNG image.
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Attempt to read the barcode image with Unicode detection enabled.
        if (File.Exists(imagePath))
        {
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                // Enable automatic detection of the text encoding.
                reader.BarcodeSettings.DetectEncoding = true;

                // Read all barcodes found in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length > 0)
                {
                    // Retrieve the decoded text from the first barcode result.
                    string decodedText = results[0].CodeText;
                    // Write the decoded Unicode text to the output file using UTF-8.
                    File.WriteAllText(outputPath, decodedText, Encoding.UTF8);
                    Console.WriteLine($"Decoded text saved to: {outputPath}");
                }
                else
                {
                    Console.WriteLine("No barcode detected in the image.");
                }
            }
        }
        else
        {
            Console.WriteLine("Barcode image file not found.");
        }
    }
}