// Title: Read PNG barcode image and list detected code types to a text file
// Description: The example loads a PNG image, scans it for various barcode symbologies, collects the detected CodeType values, and writes them to a text file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, demonstrating how to use BarCodeReader with multiple DecodeType options to detect different symbologies in an image. It shows typical usage of the BarCodeReader class, handling results via BarCodeResult, and exporting the findings. Developers often need to batch‑process images and log detected barcode types, making this pattern useful for inventory, logistics, and document processing applications.
// Prompt: Read a PNG image, retrieve each CodeType enum, and write the list to a text file.
// Tags: barcode symbology, recognition, png, text file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, detecting barcode symbologies, and writing the detected code types to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Define a temporary working directory for the demo files.
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(workDir);

        // Path to the sample PNG image.
        string imagePath = Path.Combine(workDir, "sample.png");

        // If the sample image does not exist, generate a QR code image to use for detection.
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
            {
                // Set the X dimension (module size) of the QR code in pixels.
                gen.Parameters.Barcode.XDimension.Pixels = 4;
                // Save the generated barcode as a PNG file.
                gen.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // List to hold the string representations of detected CodeType values.
        List<string> codeTypes = new List<string>();

        // Verify that the image file exists before attempting to read it.
        if (File.Exists(imagePath))
        {
            // Initialize the reader with the image and a set of barcode symbologies to decode.
            using (BarCodeReader reader = new BarCodeReader(
                imagePath,
                DecodeType.QR,
                DecodeType.Code128,
                DecodeType.EAN13,
                DecodeType.Pdf417,
                DecodeType.AustraliaPost,
                DecodeType.Mailmark,
                DecodeType.DataMatrix,
                DecodeType.Aztec,
                DecodeType.MaxiCode,
                DecodeType.MicroQR))
            {
                // Iterate through all detected barcodes in the image.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    if (result != null)
                    {
                        // Add the detected CodeType enum name to the list.
                        codeTypes.Add(result.CodeType.ToString());
                    }
                }
            }
        }
        else
        {
            Console.WriteLine($"Image file not found: {imagePath}");
        }

        // Write the collected code types to a text file.
        string outputPath = Path.Combine(workDir, "codeTypes.txt");
        File.WriteAllLines(outputPath, codeTypes);
        Console.WriteLine($"Code types written to: {outputPath}");
    }
}