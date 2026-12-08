// Title: Decode QR Code from PNG and Save Text to File
// Description: Demonstrates reading a PNG image containing a QR code using Aspose.BarCode's BarCodeReader with all supported decode types, then writing the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure the BarCodeReader for multithreaded processing, use DecodeType.AllSupportedTypes, and extract data from images. Typical use cases include batch processing of scanned documents, extracting embedded information from QR or other symbologies, and persisting results for downstream systems. Developers often need to generate sample barcodes, read them efficiently, and store the decoded values, which this snippet demonstrates.
// Prompt: Read a supplied PNG using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: qr code, decode, text file, aspose.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR code image (if missing), reads it using Aspose.BarCode,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates/loads a PNG, decodes all supported barcodes, and saves results.
    /// </summary>
    static void Main()
    {
        // Define paths for the sample image and the output text file
        string imagePath = Path.Combine(Path.GetTempPath(), "sample.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // Ensure a barcode image exists; generate a QR code if the file is missing
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Enable multithreaded processing using all available CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Create a reader that attempts to decode any supported barcode type from the image
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded text line to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to: {outputPath}");
        }
    }
}