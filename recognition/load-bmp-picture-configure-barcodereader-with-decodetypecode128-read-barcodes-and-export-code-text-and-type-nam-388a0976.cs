// Title: Read Code128 barcode from BMP image and export results to CSV
// Description: Demonstrates loading a BMP picture containing a Code128 barcode, decoding it with BarCodeReader, and writing the decoded text and symbology name to a CSV report.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and generation category. It showcases the use of BarcodeGenerator to create a barcode image, BarCodeReader with a specific DecodeType to recognize barcodes, and BarCodeResult to retrieve decoded information. Typical scenarios include batch processing of scanned images, generating reports of decoded data, and integrating barcode validation into .NET applications. Developers often need to combine image generation, selective decoding, and exporting results in common formats such as CSV.
// Prompt: Load a BMP picture, configure BarCodeReader with DecodeType.Code128, read barcodes, and export code text and type name to code128_report.csv.
// Tags: code128, barcode reading, csv export, bmp, aspose.barcode, barcode generation, barcode recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading it from a BMP file, and exporting the decoded data to a CSV report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary BMP barcode image, reads it, and writes a CSV file with the results.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the BMP image that will hold the generated barcode
        string bmpPath = Path.Combine(tempFolder, "sample.bmp");

        // Generate a Code128 barcode and save it as a BMP file
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode module size
            generator.Save(bmpPath, BarCodeImageFormat.Bmp);
        }

        // Verify that the BMP image was created successfully
        if (!File.Exists(bmpPath))
        {
            Console.WriteLine("Failed to create the BMP image.");
            return;
        }

        // Define the path for the CSV report that will contain the decoded results
        string csvPath = Path.Combine(tempFolder, "code128_report.csv");

        // Read barcodes from the BMP image using DecodeType.Code128 to limit decoding to Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(bmpPath, DecodeType.Code128))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the decoded barcode text and type name to a CSV file
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("CodeText,CodeTypeName"); // CSV header
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeText},{result.CodeTypeName}");
                }
            }
        }

        Console.WriteLine($"CSV report generated at: {csvPath}");
    }
}