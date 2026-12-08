// Title: Read PDF417 Barcode from GIF with Timeout and Save Results to Text
// Description: Demonstrates creating a PDF417 barcode image in GIF format, reading it using BarCodeReader with a 4000 ms timeout, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to decode them, covering typical scenarios such as document processing, inventory tracking, and data extraction where developers need to generate barcodes, read them programmatically, handle timeouts, and persist results. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, and related result handling utilities.
// Prompt: Create BarCodeReader with GIF file, set DecodeType to PDF417, assign Timeout 4000 ms, read barcodes, store text file.
// Tags: pdf417, barcode generation, barcode recognition, gif, timeout, aspose.barcode, text file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a PDF417 barcode, reads it with a timeout, and writes the decoded data to a text file.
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

        // Define file paths for the generated GIF image and the result text file
        string imagePath = Path.Combine(tempFolder, "sample.gif");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a PDF417 barcode with the text "SampleText" and save it as a GIF image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleText"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Gif);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader for PDF417 symbology and set a 4000 ms timeout
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Pdf417))
        {
            reader.Timeout = 4000; // Timeout in milliseconds

            try
            {
                // Read all barcodes from the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded result to the text file and also output to the console
                using (StreamWriter writer = new StreamWriter(resultPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        string line = $"{result.CodeTypeName}:{result.CodeText}";
                        writer.WriteLine(line);
                        Console.WriteLine(line);
                    }
                }

                Console.WriteLine($"Results written to: {resultPath}");
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle the case where recognition was aborted due to timeout or other issues
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
            }
        }
    }
}