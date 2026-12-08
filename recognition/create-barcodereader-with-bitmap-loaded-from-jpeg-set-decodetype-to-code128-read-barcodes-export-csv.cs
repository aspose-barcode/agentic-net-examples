// Title: Read Code128 Barcode from JPEG and Export Results to CSV
// Description: Demonstrates loading a JPEG image containing a Code128 barcode, decoding it with BarCodeReader, and writing the detection results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode image, Bitmap to load the image, BarCodeReader with a specific DecodeType to recognize barcodes, and standard .NET I/O classes to export results. Developers working with barcode scanning, image processing, or data export will find similar patterns across many Aspose.BarCode samples for generating, reading, and persisting barcode information.
// Prompt: Create BarCodeReader with Bitmap loaded from JPEG, set DecodeType to Code128, read barcodes, export CSV.
// Tags: barcode, code128, read, jpeg, csv, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it from a JPEG image,
/// and exports the recognition results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated JPEG image
        string jpegPath = Path.Combine(tempFolder, "code128.jpg");

        // Generate a Code128 barcode with sample data and save it as a JPEG file
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(jpegPath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the JPEG image was successfully created
        if (!File.Exists(jpegPath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Load the JPEG image into a Bitmap and initialize a BarCodeReader for Code128 only
        using (Bitmap bitmap = new Bitmap(jpegPath))
        using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.Code128))
        {
            // Perform barcode detection and retrieve all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare the CSV output file path
            string csvPath = Path.Combine(tempFolder, "result.csv");

            // Write detection results to CSV with UTF-8 encoding
            using (StreamWriter writer = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                // Write CSV header
                writer.WriteLine("CodeTypeName,CodeText,ReadingQuality");

                // Write each barcode result as a CSV line
                foreach (BarCodeResult result in results)
                {
                    string type = EscapeCsv(result.CodeTypeName);
                    string text = EscapeCsv(result.CodeText);
                    writer.WriteLine($"{type},{text},{result.ReadingQuality}");
                }
            }

            Console.WriteLine($"CSV exported to: {csvPath}");
        }
    }

    /// <summary>
    /// Escapes a string for safe inclusion in a CSV file.
    /// </summary>
    /// <param name="value">The string value to escape.</param>
    /// <returns>The escaped CSV string.</returns>
    static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        if (value.Contains("\"") || value.Contains(","))
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        return value;
    }
}