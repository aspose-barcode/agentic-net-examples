// Title: Read DataMatrix barcode from BMP using BarCodeReader and export results to XML
// Description: This example demonstrates how to load a BMP image containing a DataMatrix barcode, decode it with Aspose.BarCode's BarCodeReader, and export the reader state to an XML file.
// Category-Description: Aspose.BarCode barcode recognition examples – reading barcodes from images. Shows usage of BarCodeReader with Bitmap, setting DecodeType to DataMatrix, iterating over BarCodeResult, and exporting the reader state via ExportToXml. Ideal for developers needing to extract DataMatrix codes from BMP files and persist recognition details in XML.
// Prompt: Create BarCodeReader with Bitmap loaded from BMP, set DecodeType to DataMatrix, read barcodes, write XML.
// Tags: datamatrix, barcode, reading, bmp, xml, aspose.barcode, barcodereader, exporttoxml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading a DataMatrix barcode from a BMP image and exporting the reader state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample BMP if needed, reads the barcode, and writes XML output.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the BMP image and the resulting XML file
        string imagePath = Path.Combine(tempFolder, "sample.bmp");
        string xmlPath = Path.Combine(tempFolder, "reader_state.xml");

        // Ensure a BMP image with a DataMatrix barcode exists; create one if missing
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Load the bitmap from the BMP file
        using (var bitmap = new Bitmap(imagePath))
        {
            // Create BarCodeReader configured to decode only DataMatrix barcodes
            using (var reader = new BarCodeReader(bitmap, DecodeType.DataMatrix))
            {
                // Perform barcode detection
                BarCodeResult[] results = reader.ReadBarCodes();

                Console.WriteLine("Detected barcodes:");
                foreach (var result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }

                // Export the internal state of the reader to an XML file
                using (var xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    reader.ExportToXml(xmlStream);
                }

                Console.WriteLine($"Reader state exported to XML at: {xmlPath}");
            }
        }

        // Optional cleanup: remove temporary files and folder
        // Directory.Delete(tempFolder, true);
    }
}