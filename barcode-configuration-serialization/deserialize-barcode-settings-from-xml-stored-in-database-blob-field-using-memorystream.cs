// Title: Deserialize barcode settings from XML stored in a database BLOB using MemoryStream
// Description: Demonstrates exporting barcode generator settings to XML, storing them as a BLOB, and then importing the settings back to generate a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode settings serialization category. It shows how to use BarcodeGenerator, its ExportToXml and ImportFromXml methods, and related classes such as MemoryStream to persist and restore barcode configuration. Developers often need to save barcode settings in databases or files and later recreate identical barcodes without reconfiguring parameters manually.
// Prompt: Deserialize barcode settings from XML stored in a database BLOB field using a MemoryStream.
// Tags: barcode, serialization, xml, memorystream, database, qrcode, aspose.barcode, settings, import, export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates exporting and importing barcode generator settings via XML stored in a MemoryStream,
/// simulating a database BLOB, and generating a QR code image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a QR barcode, serializes its settings to XML, deserializes them,
    /// and saves the resulting barcode image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Create a barcode generator for a QR code with initial text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Adjust the X-dimension (module size) of the QR code
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Export the generator's configuration to an XML stream (simulating DB BLOB storage)
            using (var exportStream = new MemoryStream())
            {
                generator.ExportToXml(exportStream);
                byte[] xmlBlob = exportStream.ToArray(); // The XML data that would be stored in a BLOB column

                // Load the XML BLOB back into a new memory stream for import
                using (var importStream = new MemoryStream(xmlBlob))
                {
                    // Ensure the stream position is at the beginning before importing
                    importStream.Position = 0;

                    // Import the barcode settings from the XML stream into a new generator instance
                    using (var importedGenerator = BarcodeGenerator.ImportFromXml(importStream))
                    {
                        // Generate the barcode image using the imported settings
                        using (Bitmap barcodeImage = importedGenerator.GenerateBarCodeImage())
                        {
                            // Save the generated image to a temporary file for verification
                            string outputPath = Path.Combine(Path.GetTempPath(), "ImportedBarcode.png");
                            barcodeImage.Save(outputPath, ImageFormat.Png);
                            Console.WriteLine($"Barcode image saved to: {outputPath}");
                        }
                    }
                }
            }
        }
    }
}