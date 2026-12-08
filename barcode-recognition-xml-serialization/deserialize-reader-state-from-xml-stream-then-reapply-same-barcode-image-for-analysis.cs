// Title: Deserialize BarCodeReader state from XML and reuse the same barcode image
// Description: This example shows how to export a BarCodeReader's state to an XML stream, import it back, and then reapply the same barcode image for recognition.
// Category-Description: Demonstrates Aspose.BarCode state persistence using BarCodeReader.ExportToXml and BarCodeReader.ImportFromXml. Typical use cases include saving reader configurations, sharing across processes, or caching. Developers working with barcode recognition often need to serialize reader settings, then restore them to analyze identical images without reconfiguring the reader each time.
// Prompt: Deserialize the reader state from an XML stream, then reapply the same barcode image for analysis.
// Tags: barcode, qr, deserialization, xml, aspose.barcode, generation, recognition, state

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates exporting a BarCodeReader's state to XML, importing it, and reusing the same barcode image for recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, serializes the reader state, deserializes it, and reads the barcode again.
    /// </summary>
    static void Main()
    {
        // Create a temporary working folder for generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define paths for the barcode image and the XML state file
        string imagePath = Path.Combine(workFolder, "sample.png");
        string xmlPath = Path.Combine(workFolder, "readerState.xml");

        // Generate a sample QR barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize a BarCodeReader for the generated image and export its state to an XML stream
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Export the current reader configuration to XML
                reader.ExportToXml(ms);
                ms.Position = 0;

                // Optionally persist the XML to a file for inspection
                using (FileStream fs = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(fs);
                }

                // Reset stream position before importing
                ms.Position = 0;

                // Import a new BarCodeReader instance from the XML stream
                using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(ms))
                {
                    // Reapply the same barcode image and decode type to the imported reader
                    importedReader.SetBarCodeImage(imagePath);
                    importedReader.SetBarCodeReadType(DecodeType.QR);

                    // Perform barcode recognition using the imported reader
                    BarCodeResult[] results = importedReader.ReadBarCodes();
                    Console.WriteLine($"Barcodes read: {results.Length}");
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            if (File.Exists(imagePath)) File.Delete(imagePath);
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            Directory.Delete(workFolder, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}