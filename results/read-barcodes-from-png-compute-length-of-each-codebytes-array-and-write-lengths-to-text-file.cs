// Title: Read barcodes from PNG and write CodeBytes lengths to a text file
// Description: This example reads all barcodes from a PNG image, extracts the raw byte array for each barcode, computes its length, and saves the lengths to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader. The example shows how to load a PNG, decode every supported barcode type, access the CodeBytes property of each BarCodeResult, and persist derived data. Typical use cases include batch processing of scanned images, analytics on barcode payload sizes, and integration with downstream systems that require numeric metadata. Developers working with barcode scanning, image preprocessing, or data extraction will find this pattern useful.
// Prompt: Read barcodes from a PNG, compute the length of each CodeBytes array, and write the lengths to a text file.
// Tags: barcode, reading, png, codebytes, length, text file, aspose.barcode, qr, decode

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from a PNG image, calculating the length of each barcode's raw byte array,
/// and writing those lengths to a text file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample QR code image, reads all barcodes from it,
    /// computes the length of each CodeBytes array, and writes the lengths to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the sample image and output file
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeReadDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the sample PNG image and the resulting text file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "lengths.txt");

        // Generate a sample QR code image so that a PNG file exists for reading
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read all supported barcodes from the PNG and collect the length of each CodeBytes array
        List<int> lengths = new List<int>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                int len = result.CodeBytes != null ? result.CodeBytes.Length : 0;
                lengths.Add(len);
            }
        }

        // Write each length to the output text file, one length per line
        File.WriteAllLines(outputPath, lengths.Select(l => l.ToString()));

        // Inform the user about the processing result
        Console.WriteLine($"Processed {lengths.Count} barcode(s). Lengths written to: {outputPath}");
    }
}