// Title: Read Code39 Barcodes from PNG and Save Results to Text File
// Description: This example loads a PNG image, uses Aspose.BarCode's BarCodeReader with DecodeType.Code39 to detect barcodes, and writes the decoded values to a text file.
// Category-Description: Demonstrates barcode recognition using Aspose.BarCode. It focuses on the BarCodeReader class with specific DecodeType settings, a common scenario for extracting Code39 data from images. Developers often need to read barcodes from files and export results for further processing, making this pattern useful in batch processing, data entry automation, and inventory systems.
// Prompt: Load a PNG image, instantiate BarCodeReader with DecodeType.Code39, read barcodes, and save results to results.txt.
// Tags: code39, barcode, recognition, file-io, text-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates (if needed) a Code39 barcode image,
/// reads the barcode using Aspose.BarCode, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine temporary directory and construct file paths
        string tempDir = Path.GetTempPath();
        string imagePath = Path.Combine(tempDir, "sample_code39.png");
        string resultPath = Path.Combine(tempDir, "results.txt");

        // Generate a sample Code39 barcode image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "ABC123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read barcodes from the image using DecodeType.Code39
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code39))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode result to the output text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine($"Barcode reading completed. Results saved to: {resultPath}");
    }
}