// Title: Read All Supported Barcodes from a PNG Image and Output CSV
// Description: Demonstrates using Aspose.BarCode BarCodeReader to decode any barcode type present in a PNG file and write the results as a CSV list.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class together with DecodeType.AllSupportedTypes to automatically detect and read all supported symbologies in an image. Typical scenarios include batch processing of scanned documents, inventory verification, and quality control where multiple barcode formats may appear. Developers often need to extract barcode data and related geometry for downstream processing or reporting.
// Prompt: Use BarCodeReader with PNG file, set DecodeType to AllSupportedTypes, read barcodes, output CSV list.
// Tags: barcode symbology, barcode reading, png, csv, aspose.barcode, barcodereader, decodetype, allsupportedtypes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR code, reads all supported barcodes from the generated PNG,
/// and prints the results in CSV format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample QR barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read barcodes from the image using DecodeType.AllSupportedTypes
        try
        {
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // Output CSV header
                Console.WriteLine("CodeTypeName,CodeText,ReadingQuality,Angle,X,Y,Width,Height");

                // Iterate over each detected barcode and output its details
                foreach (BarCodeResult result in results)
                {
                    var rect = result.Region.Rectangle;
                    string line = string.Format(
                        "{0},{1},{2:F2},{3:F2},{4:F2},{5:F2},{6:F2}",
                        result.CodeTypeName,
                        result.CodeText,
                        result.ReadingQuality,
                        result.Region.Angle,
                        rect.X,
                        rect.Y,
                        rect.Width,
                        rect.Height);
                    Console.WriteLine(line);
                }
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error reading barcode: " + ex.Message);
        }
        finally
        {
            // Clean up temporary files and folder
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}