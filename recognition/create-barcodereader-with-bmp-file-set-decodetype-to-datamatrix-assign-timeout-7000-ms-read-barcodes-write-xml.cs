// Title: Read DataMatrix barcode from BMP and export results to XML
// Description: Demonstrates creating a DataMatrix barcode image, reading it with a BarCodeReader configured for DataMatrix decoding and a custom timeout, and exporting the recognition results to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with specific DecodeType and Timeout settings. It shows typical usage of BarcodeGenerator for image creation, BarCodeReader for decoding, and ExportToXml for obtaining detailed recognition data—common tasks for developers integrating barcode scanning and reporting features.
// Prompt: Create BarCodeReader with BMP file, set DecodeType to DataMatrix, assign Timeout 7000 ms, read barcodes, write XML.
// Tags: datamatrix, barcode, recognition, timeout, xml, aspose.barcode, generation, reading

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it, and exporting recognition results to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with a timeout, and saves the recognition XML.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the generated barcode image and the resulting XML
        string barcodePath = Path.Combine(tempDir, "datamatrix.bmp");
        string xmlPath = Path.Combine(tempDir, "result.xml");

        // Generate a DataMatrix barcode and save it as a BMP image
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize BarCodeReader for the BMP file, specifying DataMatrix as the decode type
        using (var reader = new BarCodeReader(barcodePath, DecodeType.DataMatrix))
        {
            // Set a custom timeout of 7000 milliseconds for the recognition process
            reader.Timeout = 7000; // milliseconds

            try
            {
                // Perform barcode recognition
                BarCodeResult[] results = reader.ReadBarCodes();
                Console.WriteLine($"Barcodes found: {results.Length}");

                // Output each recognized barcode's type and text
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or other abort scenarios
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
            }

            // Export the full recognition state to an XML document
            using (var ms = new MemoryStream())
            {
                reader.ExportToXml(ms);
                File.WriteAllBytes(xmlPath, ms.ToArray());
                Console.WriteLine($"Recognition XML saved to: {xmlPath}");
            }
        }

        // Optional cleanup of temporary files
        // Directory.Delete(tempDir, true);
    }
}