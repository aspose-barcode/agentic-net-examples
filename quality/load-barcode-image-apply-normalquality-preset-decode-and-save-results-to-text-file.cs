// Title: Decode a Code128 barcode using NormalQuality preset and save results to a text file
// Description: Loads a barcode image (generates one if missing), decodes it with the NormalQuality preset, and writes the decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode, BarCodeReader with QualitySettings to decode it, and standard .NET I/O to persist results. Developers working with barcode creation, high‑quality scanning, or batch processing often need these APIs to automate barcode handling in applications.
// Prompt: Load a barcode image, apply NormalQuality preset, decode, and save results to a text file.
// Tags: code128, decode, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading (or generating) a barcode image, decoding it with NormalQuality settings,
/// and writing the decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image preparation, barcode decoding, and result persistence.
    /// </summary>
    static void Main()
    {
        // Determine temporary directory and construct file paths for the barcode image and result text file.
        string tempDir = Path.GetTempPath();
        string barcodePath = Path.Combine(tempDir, "sample_barcode.png");
        string resultPath = Path.Combine(tempDir, "barcode_results.txt");

        // Ensure a barcode image exists; generate one if it is missing.
        if (!File.Exists(barcodePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the barcode image now exists; abort if it still cannot be found.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine($"Barcode image not found: {barcodePath}");
            return;
        }

        // Decode the barcode using the NormalQuality preset for balanced speed and accuracy.
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.QualitySettings = QualitySettings.NormalQuality;
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write decoding results to the specified text file.
            using (var writer = new StreamWriter(resultPath, false))
            {
                if (results.Length == 0)
                {
                    writer.WriteLine("No barcodes detected.");
                }
                else
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }
            }
        }

        // Inform the user that the operation has completed successfully.
        Console.WriteLine($"Decoding completed. Results saved to: {resultPath}");
    }
}