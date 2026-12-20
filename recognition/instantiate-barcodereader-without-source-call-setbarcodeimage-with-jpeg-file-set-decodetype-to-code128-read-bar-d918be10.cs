// Title: Read Code128 barcode from JPEG image and export results to CSV
// Description: This example generates a Code128 barcode, saves it as a JPEG, reads it using BarCodeReader, and writes the decoded values to a CSV file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition workflows. It shows how to use BarcodeGenerator to create an image, BarCodeReader to decode specific symbologies (e.g., Code128), and standard .NET I/O to export results. Developers working with barcode scanning, image processing, or data export will find this pattern useful for batch processing and reporting.
// Prompt: Instantiate BarCodeReader without source, call SetBarCodeImage with JPEG file, set DecodeType to Code128, read barcodes, export CSV.
// Tags: barcode, code128, read, export, csv, aspose.barcode, generation, recognition, jpeg

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading it from a JPEG image, and exporting the decoded results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode image, reads it, and writes results to CSV.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated barcode image
        string imagePath = Path.Combine(tempFolder, "code128.jpg");

        // Generate a Code128 barcode and save it as a JPEG image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image file not found.");
            return;
        }

        // Initialize the barcode reader without providing a source image
        using (var reader = new BarCodeReader())
        {
            // Load the JPEG image into the reader
            reader.SetBarCodeImage(imagePath);

            // Restrict decoding to Code128 symbology for performance
            reader.SetBarCodeReadType(DecodeType.Code128);

            // Perform the barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Export the recognition results to a CSV file
            string csvPath = Path.Combine(tempFolder, "results.csv");
            using (var writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("CodeTypeName,CodeText");
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName},{result.CodeText}");
                }
            }

            // Output summary information to the console
            Console.WriteLine($"Barcodes read: {results.Length}");
            Console.WriteLine($"CSV exported to: {csvPath}");
        }
    }
}