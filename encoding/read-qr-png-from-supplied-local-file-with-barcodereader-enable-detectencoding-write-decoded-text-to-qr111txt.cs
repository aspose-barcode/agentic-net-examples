// Title: Read QR Code from PNG and Save Decoded Text to File
// Description: Demonstrates how to read a QR code image using Aspose.BarCode's BarCodeReader, enable automatic encoding detection, and write the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.QR and BarcodeSettings.DetectEncoding. Typical use cases include extracting data from QR code images in batch processing or automated workflows. Developers often need to configure detection settings, handle various image sources, and output results to files or databases.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to qr111.txt.
// Tags: qr,barcode,recognition,read,decode,encoding,textfile,aspose.barcode,barcodegenerator,barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from a PNG file, enables encoding detection,
/// and writes the decoded text to a file named <c>qr111.txt</c>.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the path to a QR code image.
    /// If no valid path is provided, a sample QR code image is generated for demonstration.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine the input file path: use argument if valid, otherwise generate a sample QR image.
        string inputPath;
        if (args.Length > 0 && File.Exists(args[0]))
        {
            inputPath = args[0];
        }
        else
        {
            // Create a temporary directory and generate a sample QR code image if it does not already exist.
            string tempDir = Path.GetTempPath();
            inputPath = Path.Combine(tempDir, "sample_qr.png");
            if (!File.Exists(inputPath))
            {
                using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, "Sample QR"))
                {
                    gen.Parameters.Barcode.XDimension.Pixels = 4;
                    gen.Save(inputPath, BarCodeImageFormat.Png);
                }
            }
        }

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the output text file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr111.txt");

        try
        {
            // Set the decode type to QR and create a BarCodeReader for the input image.
            BaseDecodeType decodeType = DecodeType.QR;
            using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
            {
                // Enable automatic detection of the text encoding used in the QR code.
                reader.BarcodeSettings.DetectEncoding = true;

                // Read all barcodes in the image; write the first decoded text to the output file.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    File.WriteAllText(outputPath, result.CodeText ?? string.Empty);
                    Console.WriteLine($"Decoded text written to {outputPath}");
                    break; // Only the first result is needed.
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during barcode reading.
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}