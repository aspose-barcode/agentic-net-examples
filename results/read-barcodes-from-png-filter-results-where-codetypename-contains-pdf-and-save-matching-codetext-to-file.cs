// Title: Read PDF417 barcodes from PNG and save matching texts to a file
// Description: Demonstrates generating a PDF417 barcode image, reading it, filtering results whose CodeTypeName contains "PDF", and writing the matching CodeText values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and common classes like EncodeTypes, DecodeType, and BarCodeResult. Developers often need to generate barcodes, read them from images, filter by symbology, and export the decoded data for further processing.
// Prompt: Read barcodes from a PNG, filter results where CodeTypeName contains 'PDF', and save matching CodeText to a file.
// Tags: pdf417, barcode generation, barcode recognition, png, text file, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a PDF417 barcode, reads it back,
/// filters results by symbology name, and writes matching texts to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "result.txt");

        // Generate a PDF417 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Text"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read all barcodes from the image and collect texts where the symbology name contains "PDF"
        List<string> matchingTexts = new List<string>();
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                if (!string.IsNullOrEmpty(result.CodeTypeName) && result.CodeTypeName.Contains("PDF"))
                {
                    matchingTexts.Add(result.CodeText);
                }
            }
        }

        // Write the matching barcode texts to the output file, if any were found
        if (matchingTexts.Count > 0)
        {
            File.WriteAllLines(outputPath, matchingTexts);
            Console.WriteLine($"Found {matchingTexts.Count} matching barcode(s). Output written to: {outputPath}");
        }
        else
        {
            Console.WriteLine("No matching barcodes found.");
        }
    }
}