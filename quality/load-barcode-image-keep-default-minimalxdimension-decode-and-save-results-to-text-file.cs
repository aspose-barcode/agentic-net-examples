// Title: Decode a QR barcode image and save results to a text file
// Description: Loads a generated QR barcode image, decodes it using the default MinimalXDimension, and writes the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode, BarCodeReader to decode it, and standard .NET I/O classes to persist results. Developers working with barcode creation, scanning, or data extraction often need to generate sample images, read various symbologies, and store decoded data for further processing or reporting.
// Prompt: Load a barcode image, keep default MinimalXDimension, decode, and save results to a text file.
// Tags: qr, barcode, decode, text file, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR barcode, decoding it with default MinimalXDimension,
/// and writing the decoded data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, decodes it, and saves the results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the result text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample QR barcode image using the default MinimalXDimension
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Decode the barcode image; no changes to MinimalXDimension are required
        try
        {
            using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write decoding results to a text file
                using (StreamWriter writer = new StreamWriter(resultPath, false))
                {
                    if (results.Length == 0)
                    {
                        writer.WriteLine("No barcodes detected.");
                    }
                    else
                    {
                        foreach (BarCodeResult result in results)
                        {
                            writer.WriteLine($"CodeTypeName: {result.CodeTypeName}");
                            writer.WriteLine($"CodeText: {result.CodeText}");
                            writer.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                            writer.WriteLine();
                        }
                    }
                }
            }

            Console.WriteLine("Decoding completed. Results saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during barcode reading: " + ex.Message);
        }
    }
}