// Title: Read multiple barcodes from a combined image and serialize reader settings to XML
// Description: This example generates Code128 and QR barcodes, merges them into a single image, reads both barcodes using custom reader options, and demonstrates exporting and importing the reader configuration as XML.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows, covering BarcodeGenerator, BarCodeReader, custom BarcodeSettings, QualitySettings, and XML serialization of reader state. Useful for developers needing to process multiple symbologies in one image, persist reader configurations, or integrate barcode handling into automated pipelines.
// Prompt: Implement support for custom reader options, such as reading multiple barcodes per image, and serialize them to XML.
// Tags: barcode generation, barcode recognition, multiple symbologies, xml serialization, custom reader options, aspose.barcode, code128, qr

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, image composition, multi‑barcode reading with custom options,
/// and exporting/importing reader settings to XML using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, combines them, reads them with custom settings,
    /// and shows how to persist and restore reader configuration via XML.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for all generated files
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for individual barcodes, the combined image, and the XML state file
        string barcode1Path = Path.Combine(workDir, "code128.png");
        string barcode2Path = Path.Combine(workDir, "qr.png");
        string combinedPath = Path.Combine(workDir, "combined.png");
        string xmlPath = Path.Combine(workDir, "readerState.xml");

        // Generate the first barcode (Code128) and save it as PNG
        using (var generator1 = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            generator1.Save(barcode1Path, BarCodeImageFormat.Png);
        }

        // Generate the second barcode (QR) and save it as PNG
        using (var generator2 = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            generator2.Save(barcode2Path, BarCodeImageFormat.Png);
        }

        // Combine both barcode images into a single bitmap with a small vertical gap
        using (var bmp1 = new Bitmap(barcode1Path))
        using (var bmp2 = new Bitmap(barcode2Path))
        {
            int combinedWidth = Math.Max(bmp1.Width, bmp2.Width);
            int combinedHeight = bmp1.Height + bmp2.Height + 10; // 10 px gap between images

            using (var combinedBitmap = new Bitmap(combinedWidth, combinedHeight))
            using (var graphics = Graphics.FromImage(combinedBitmap))
            {
                graphics.Clear(Color.White);
                graphics.DrawImage(bmp1, 0, 0);
                graphics.DrawImage(bmp2, 0, bmp1.Height + 10);
                combinedBitmap.Save(combinedPath, ImageFormat.Png);
            }
        }

        // Verify that the combined image was created successfully
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Failed to create combined barcode image.");
            return;
        }

        // Initialize BarCodeReader with the combined image and enable all supported symbologies
        using (var reader = new BarCodeReader(combinedPath, DecodeType.AllSupportedTypes))
        {
            // Apply custom reader options
            reader.BarcodeSettings.StripFNC = true;          // Remove Function Code characters
            reader.QualitySettings = QualitySettings.HighQuality; // Use high‑quality processing

            // Export the current reader configuration to an XML file
            reader.ExportToXml(xmlPath);
            Console.WriteLine($"Reader state exported to XML: {xmlPath}");

            // Read all barcodes present in the combined image
            Console.WriteLine("Reading barcodes from combined image:");
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // Import the previously saved reader configuration from XML and read again
        using (var importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // The image source is not stored in the XML, so set it explicitly
            importedReader.SetBarCodeImage(combinedPath);

            // Read barcodes using the imported settings
            Console.WriteLine("Reading barcodes with imported reader settings:");
            foreach (var result in importedReader.ReadBarCodes())
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // Optional cleanup of temporary files and directories
        try
        {
            Directory.Delete(workDir, true);
        }
        catch
        {
            // Suppress any cleanup errors (e.g., files in use)
        }
    }
}