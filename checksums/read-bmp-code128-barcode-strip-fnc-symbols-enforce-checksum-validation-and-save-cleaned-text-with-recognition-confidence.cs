// Title: Read BMP Code128 barcode, strip FNC symbols, enforce checksum validation, and save results
// Description: This example generates a Code128 barcode saved as a BMP image, then reads it while stripping FNC symbols and enforcing checksum validation, finally writing the decoded text along with confidence metrics to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, focusing on Code128 symbology. It showcases configuring BarcodeGenerator, using BarCodeReader with StripFNC and ChecksumValidation settings, and extracting confidence and reading quality. Ideal for developers needing to clean barcode data, validate checksums, and log recognition results in batch processing scenarios.
// Prompt: Read a BMP Code128 barcode, strip FNC symbols, enforce checksum validation, and save cleaned text with recognition confidence.
// Tags: code128, bmp, barcode, stripfnc, checksum, recognition, confidence, aspose.barcode, generation, reading, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 BMP barcode, reads it with specific
/// settings (StripFNC and checksum validation), and writes the decoded text and
/// confidence information to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition, and result export.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempDir, "code128.bmp");
        string outputPath = Path.Combine(tempDir, "result.txt");

        // Generate a Code128 barcode image (BMP format)
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f; // Set module width
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Barcode image not found: {imagePath}");
            return;
        }

        // Initialize the reader with StripFNC enabled and checksum validation turned on
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each result (code text, confidence, reading quality) to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    string line = $"CodeText:{result.CodeText}, Confidence:{result.Confidence}, ReadingQuality:{result.ReadingQuality}";
                    writer.WriteLine(line);
                    Console.WriteLine(line);
                }
            }
        }

        // Inform the user where the result file is located
        Console.WriteLine($"Result saved to: {outputPath}");
    }
}