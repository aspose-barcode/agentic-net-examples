// Title: Decode a barcode image with low quality setting and save results to a text file
// Description: This example loads a generated barcode image, sets the barcode reader quality to low, decodes the barcode, and writes the decoded information to a text file.
// Category-Description: Aspose.BarCode barcode decoding examples – demonstrates how to use BarCodeReader with QualitySettings to control decoding performance, read various barcode symbologies, and export results. Typical use cases include batch processing of scanned images, low‑resolution scans, or performance‑critical applications. Developers often work with BarcodeGenerator, BarCodeReader, and related classes to generate, read, and manipulate barcode data.
// Prompt: Load a barcode image, set BarcodeQuality to Low, decode, and save results to a text file.
// Tags: barcode decoding, low quality, result export, text file, aspose.barcode, code128, generation, reading

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates loading a barcode image, configuring low‑quality decoding,
/// extracting barcode information, and persisting the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, decodes it with low quality,
    /// and writes the decoded details to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the decoding result text file
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Prepare a collection to hold the decoded output lines
        List<string> outputLines = new List<string>();

        // Decode the barcode using BarCodeReader with low quality settings
        using (var reader = new BarCodeReader(barcodePath))
        {
            // Set the decoding quality to low to simulate performance‑oriented scenarios
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            // Iterate through all detected barcodes (in this case, just one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                outputLines.Add($"CodeType: {result.CodeTypeName}");
                outputLines.Add($"CodeText: {result.CodeText}");
                outputLines.Add($"Confidence: {result.Confidence}");
                outputLines.Add($"ReadingQuality: {result.ReadingQuality}");
                outputLines.Add(string.Empty); // Add an empty line for readability
            }
        }

        // Write the collected decoding information to the result text file
        File.WriteAllLines(resultPath, outputLines);

        // Inform the user where the results have been saved
        Console.WriteLine("Decoding completed. Results saved to:");
        Console.WriteLine(resultPath);
    }
}