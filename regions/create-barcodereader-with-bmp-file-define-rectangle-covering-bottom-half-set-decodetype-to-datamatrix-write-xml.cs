// Title: Read DataMatrix barcode from bottom half of BMP and export reader state to XML
// Description: Demonstrates creating a BarCodeReader for a BMP image, limiting the scan area to the bottom half, decoding only DataMatrix symbols, and exporting the reader state to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode reading and processing category, showcasing how to configure BarCodeReader with a specific region, select a decode type, and serialize the reader state. It uses key API classes such as BarcodeGenerator, BarCodeReader, DecodeType, and the ExportToXml method. Typical use cases include scanning barcodes in defined image sections and persisting reader information for debugging or audit purposes.
// Prompt: Create BarCodeReader with BMP file, define Rectangle covering bottom half, set DecodeType to DataMatrix, write XML.
// Tags: datamatrix, barcode, reading, region, xml, export, aspose.barcode, bmp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a DataMatrix barcode, reads it from the bottom half of the image,
/// and exports the BarCodeReader state to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, region‑specific reading, and XML export.
    /// </summary>
    static void Main()
    {
        // Define temporary directory and file paths
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "datamatrix.bmp");
        string xmlPath = Path.Combine(tempDir, "reader_state.xml");

        // Generate a DataMatrix barcode image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleText"))
            {
                // Set pixel size for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Load the bitmap to obtain its dimensions
        using (Bitmap bmp = new Bitmap(imagePath))
        {
            int width = bmp.Width;
            int height = bmp.Height;

            // Define a rectangle that covers the bottom half of the image
            Rectangle bottomHalf = new Rectangle(0, height / 2, width, height - height / 2);

            // Create BarCodeReader for the specified region and restrict decoding to DataMatrix symbols
            using (BarCodeReader reader = new BarCodeReader(bmp, bottomHalf, DecodeType.DataMatrix))
            {
                // Read barcodes within the region (optional demonstration)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Detected: {result.CodeTypeName} - {result.CodeText}");
                }

                // Export the reader's internal state to an XML document
                using (MemoryStream ms = new MemoryStream())
                {
                    reader.ExportToXml(ms);
                    ms.Position = 0;
                    File.WriteAllBytes(xmlPath, ms.ToArray());
                }

                Console.WriteLine($"Reader state exported to: {xmlPath}");
            }
        }
    }
}