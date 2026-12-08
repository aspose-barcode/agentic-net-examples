// Title: Read Code128 Barcode from JPEG and Export Results to CSV
// Description: Demonstrates how to generate a Code128 barcode image, read it using BarCodeReader with a specific timeout, and write the decoded information to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader to decode them, and standard .NET I/O for exporting results. Developers often need to batch‑process images, apply time‑outs for performance, and export decoded data for reporting or integration purposes. The key API classes include BarcodeGenerator, BarCodeReader, BarCodeResult, and related enums.
// Prompt: Create BarCodeReader with JPEG file, set DecodeType to Code128, assign Timeout 3000 ms, read barcodes, export CSV.
// Tags: code128, barcode, generation, recognition, csv, timeout, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it from a JPEG file,
/// and exports the decoded information to a CSV file.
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

        // Define file paths for the generated barcode image and the CSV output
        string imagePath = Path.Combine(tempFolder, "code128.jpg");
        string csvPath = Path.Combine(tempFolder, "result.csv");

        // Generate a Code128 barcode image and save it as JPEG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image file was created successfully before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Set up the barcode reader to decode only Code128 symbology from the JPEG file
        BaseDecodeType decodeType = DecodeType.Code128;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Apply a 3000 ms timeout to prevent long‑running recognition attempts
            reader.Timeout = 3000; // milliseconds

            BarCodeResult[] results;
            try
            {
                // Perform the barcode recognition
                results = reader.ReadBarCodes();
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or other abort scenarios
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
                return;
            }

            // Export the recognition results to a CSV file
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("CodeType,CodeText,ReadingQuality");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName},{result.CodeText},{result.ReadingQuality}");
                }
            }

            Console.WriteLine($"Read {results.Length} barcode(s). CSV saved to: {csvPath}");
        }
    }
}