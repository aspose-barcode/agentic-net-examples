// Title: Read and Group Barcodes from PNG Files, Exporting Text per Code Type
// Description: The example generates sample barcode images, reads them back, groups the decoded results by their CodeType, and writes each group's code texts to separate text files. This demonstrates how to process multiple barcode types in bulk.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition and generation category, illustrating the use of BarcodeGenerator, BarCodeReader, and related result classes. Developers often need to decode various symbologies from image files, categorize them, and export the decoded data for reporting or further processing. The code shows typical patterns for batch processing, grouping by BaseDecodeType, and file output.
// Prompt: Read barcodes from a PNG, group them by CodeType enum, and write each group's CodeText to separate text files.
// Tags: barcode,qr,code128,datamatrix,recognition,generation,grouping,txt,aspose.barcode,aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating sample barcodes, reading them, grouping by <see cref="BaseDecodeType"/>,
/// and writing each group's decoded text to separate files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition, grouping, and file output.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcodes to generate (type, text, file name)
        var samples = new List<(BaseEncodeType encodeType, string codeText, string fileName)>
        {
            (EncodeTypes.QR, "Sample QR Code", "qr.png"),
            (EncodeTypes.Code128, "SampleCode128", "code128.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png")
        };

        // Generate sample barcode images and save them as PNG files
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            using (var generator = new BarcodeGenerator(sample.encodeType, sample.codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Dictionary to hold groups: key = barcode type, value = list of decoded texts
        var groups = new Dictionary<BaseDecodeType, List<string>>();

        // Read each generated PNG, decode all supported barcodes, and populate the groups dictionary
        foreach (var sample in samples)
        {
            string filePath = Path.Combine(tempFolder, sample.fileName);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Ensure a list exists for the current CodeType, then add the decoded text
                    if (!groups.TryGetValue(result.CodeType, out var list))
                    {
                        list = new List<string>();
                        groups[result.CodeType] = list;
                    }
                    list.Add(result.CodeText);
                }
            }
        }

        // Write each group's decoded texts to a separate .txt file named after the CodeType
        foreach (var kvp in groups)
        {
            string outputFile = Path.Combine(tempFolder, $"{kvp.Key}.txt");
            File.WriteAllLines(outputFile, kvp.Value);
            Console.WriteLine($"Written {kvp.Value.Count} entries for {kvp.Key} to {outputFile}");
        }

        Console.WriteLine("Processing completed.");
    }
}