// Title: Read Code128 barcode from JPEG image and export results to CSV
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to decode a Code128 barcode stored in a JPEG file, retrieve the number of barcodes found, and write the decoded information to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with specific DecodeType settings. It illustrates typical tasks such as loading an image, configuring the reader for a particular symbology (Code128), extracting barcode data, and exporting results for further processing. Developers working with barcode scanning, data extraction, or integration with reporting tools often need similar patterns.
// Prompt: Create BarCodeReader with JPEG file, set DecodeType to Code128, invoke ReadBarCodes, read FoundCount, save CSV.
// Tags: code128, barcode, reading, csv, aspose.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 barcode image (if missing),
/// reads it using <see cref="BarCodeReader"/>, displays the number of barcodes found,
/// and writes the decoded results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the output CSV
        string imagePath = Path.Combine(tempFolder, "code128.jpg");
        string csvPath = Path.Combine(tempFolder, "results.csv");

        // Generate a sample Code128 barcode image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Jpeg);
            }
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image file not found.");
            return;
        }

        // Initialize the reader to decode only Code128 barcodes from the JPEG file
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Retrieve the total number of barcodes found
            int foundCount = reader.FoundCount;
            Console.WriteLine($"FoundCount: {foundCount}");

            // Write the detection results to a CSV file
            using (var writer = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                // CSV header
                writer.WriteLine("CodeText,CodeTypeName,ReadingQuality");

                // Iterate through each detected barcode and output its details
                foreach (var result in results)
                {
                    // Escape double quotes and commas in the code text for CSV compliance
                    string codeText = result.CodeText?.Replace("\"", "\"\"");
                    if (codeText != null && codeText.Contains(","))
                    {
                        codeText = $"\"{codeText}\"";
                    }

                    // Write a CSV line with the barcode data
                    writer.WriteLine($"{codeText},{result.CodeTypeName},{result.ReadingQuality}");
                }
            }

            Console.WriteLine($"CSV file saved to: {csvPath}");
        }
    }
}