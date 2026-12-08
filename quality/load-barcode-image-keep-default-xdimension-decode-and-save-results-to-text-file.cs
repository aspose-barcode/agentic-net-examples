// Title: Decode QR barcode and save results to a text file
// Description: This example loads a QR barcode image generated with default XDimension, decodes it, and writes the symbology and decoded text to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows. It shows how to create a barcode with BarcodeGenerator, read it using BarCodeReader, and process BarCodeResult objects. Typical for applications that need to batch‑process scanned images, extract data, and store results. Developers often use these APIs for inventory, ticketing, or document automation scenarios.
// Prompt: Load a barcode image, keep default XDimension, decode, and save results to a text file.
// Tags: qr, barcode, decode, recognition, text file, aspose.barcode, generation, reading

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, decoding it with default settings, and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR barcode, decodes it, and writes the decoded information to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to hold the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the text file that will contain the results
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a QR barcode using the default XDimension (no explicit size changes)
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine($"Barcode image not found: {barcodePath}");
            return;
        }

        // Decode the barcode image; the reader uses default settings, preserving the original XDimension
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result (type and text) to the output text file
            using (StreamWriter writer = new StreamWriter(resultPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    string line = $"{result.CodeTypeName}:{result.CodeText}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to: {resultPath}");
        }
    }
}