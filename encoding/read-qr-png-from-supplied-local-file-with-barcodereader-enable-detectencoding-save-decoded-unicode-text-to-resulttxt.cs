// Title: Read QR Code from PNG and Save Decoded Text to File
// Description: Demonstrates reading a QR code image using Aspose.BarCode BarCodeReader with encoding detection enabled, then writing the decoded Unicode text to a result file.
// Category-Description: This example belongs to the Aspose.BarCode reading and decoding category, showcasing how to use BarCodeReader with DecodeType.QR, enable DetectEncoding, and handle Unicode text. It illustrates typical use cases such as extracting data from QR images and saving it to a text file, using key classes like BarcodeReader, BarcodeGenerator, and BarCodeImageFormat. Developers working with barcode scanning, QR code processing, or data extraction will find this pattern useful.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, save decoded Unicode text to result.txt.
// Tags: qr, barcode, read, detectencoding, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code if missing, reads it using BarCodeReader with encoding detection,
/// and writes the decoded Unicode text to a result file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument for the QR image.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use argument if provided, otherwise a temp file.
        string inputPath;
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            inputPath = args[0];
        }
        else
        {
            inputPath = Path.Combine(Path.GetTempPath(), "sample_qr.png");
        }

        // If the QR image does not exist, generate a sample QR code containing Unicode text.
        if (!File.Exists(inputPath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR))
            {
                generator.SetCodeText("Hello 世界", Encoding.UTF8);
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        // Define the output text file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "result.txt");

        try
        {
            // Open the QR image with BarCodeReader and enable automatic encoding detection.
            using (var reader = new BarCodeReader(inputPath, DecodeType.QR))
            {
                reader.BarcodeSettings.DetectEncoding = true;

                var sb = new StringBuilder();

                // Iterate through all detected barcodes (typically one) and collect their text.
                foreach (var result in reader.ReadBarCodes())
                {
                    sb.AppendLine(result.CodeText);
                }

                // Write the accumulated decoded text to the result file.
                File.WriteAllText(outputPath, sb.ToString());
            }

            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during generation, reading, or file I/O.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}