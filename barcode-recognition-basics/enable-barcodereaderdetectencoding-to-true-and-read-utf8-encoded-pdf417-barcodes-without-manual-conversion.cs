// Title: Read UTF-8 PDF417 Barcodes with DetectEncoding Enabled
// Description: Demonstrates generating a PDF417 barcode containing UTF‑8 text and reading it back using BarCodeReader with DetectEncoding set to true, eliminating manual encoding conversion.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create a PDF417 symbology with ECI UTF‑8 encoding and BarCodeReader to decode the barcode while automatically detecting the character set. Developers working with international text, multi‑language data, or any scenario requiring accurate encoding handling will find these APIs essential for creating and reading barcodes without manual conversion steps.
// Prompt: Enable BarCodeReader.DetectEncoding to true and read UTF8 encoded PDF417 barcodes without manual conversion.
// Tags: pdf417, barcode, encoding, detection, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PDF417 barcode with UTF‑8 encoded text
/// and reads it back using automatic encoding detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves it to a temporary file,
    /// then reads the barcode with DetectEncoding enabled and prints the results.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder to store the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "pdf417.png");

        // Generate a PDF417 barcode that contains UTF‑8 encoded Unicode text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417))
        {
            string unicodeText = "Aspose常に先を行く";
            // Set the code text with explicit UTF‑8 encoding
            generator.SetCodeText(unicodeText, Encoding.UTF8);
            // Configure PDF417 specific parameters for ECI (Extended Channel Interpretation) encoding
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI;
            generator.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.UTF8;
            // Save the barcode image as PNG
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read the barcode image with automatic encoding detection enabled
        using (var reader = new BarCodeReader(imagePath, DecodeType.Pdf417))
        {
            // Enable detection of the original text encoding (UTF‑8 in this case)
            reader.BarcodeSettings.DetectEncoding = true;
            // Iterate through all detected barcodes (only one expected here)
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }
    }
}