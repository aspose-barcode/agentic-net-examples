// Title: Limit BarCodeReader to Specific Symbologies (QR Code and PDF417)
// Description: Demonstrates generating QR Code and PDF417 barcodes, then reading them while restricting the BarCodeReader to those symbologies for improved performance.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to decode them. Developers often need to limit decoding to particular symbologies (e.g., QR, PDF417) to reduce processing time and resource usage, especially when handling large batches of images. The key API classes illustrated are BarcodeGenerator, BarCodeReader, EncodeTypes, and DecodeType.
// Prompt: Limit BarCodeReader to specific symbologies such as QR Code and PDF417 for performance.
// Tags: barcode, symbology, generation, recognition, performance, qr, pdf417, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates QR Code and PDF417 barcodes, then reads them while limiting the
/// <see cref="BarCodeReader"/> to those specific symbologies for faster decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, reads them with
    /// a symbology filter, and cleans up all temporary resources.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder to store generated barcode images.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Define file paths for the QR Code and PDF417 images.
        // --------------------------------------------------------------------
        string qrPath = Path.Combine(tempFolder, "qr.png");
        string pdf417Path = Path.Combine(tempFolder, "pdf417.png");

        // --------------------------------------------------------------------
        // Generate a QR Code image containing the text "Hello QR".
        // --------------------------------------------------------------------
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "Hello QR"))
        {
            qrGenerator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Generate a PDF417 image containing the text "Hello PDF417".
        // --------------------------------------------------------------------
        using (var pdfGenerator = new BarcodeGenerator(EncodeTypes.Pdf417, "Hello PDF417"))
        {
            pdfGenerator.Save(pdf417Path, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Collect the generated file paths for processing.
        // --------------------------------------------------------------------
        var files = new[] { qrPath, pdf417Path };

        // --------------------------------------------------------------------
        // Read each barcode image, limiting the reader to QR and PDF417 symbologies.
        // This improves performance by avoiding unnecessary decoding attempts.
        // --------------------------------------------------------------------
        foreach (string file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            // The BarCodeReader constructor accepts a list of DecodeType values to filter.
            using (var reader = new BarCodeReader(file, DecodeType.QR, DecodeType.Pdf417))
            {
                BarCodeResult[] results = reader.ReadBarCodes();
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Clean up: delete generated images and remove the temporary folder.
        // --------------------------------------------------------------------
        try
        {
            foreach (string file in files)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }

            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}