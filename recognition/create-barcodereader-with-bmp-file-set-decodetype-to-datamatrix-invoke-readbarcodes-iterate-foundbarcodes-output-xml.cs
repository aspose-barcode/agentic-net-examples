// Title: Read DataMatrix barcode from BMP and output XML
// Description: Demonstrates creating a DataMatrix barcode, saving it as a BMP image, reading it back using BarCodeReader, and exporting the results as XML.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader with a specific DecodeType to recognize them, and standard .NET XML classes to format the output. Developers working with barcode imaging, automated scanning, or data exchange often need to generate barcodes, read them from image files, and serialize results for further processing.
// Prompt: Create BarCodeReader with BMP file, set DecodeType to DataMatrix, invoke ReadBarCodes, iterate FoundBarCodes, output XML.
// Tags: datamatrix, barcode, generation, recognition, xml, aspose.barcode

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a DataMatrix barcode, reads it from a BMP file,
/// and prints the recognized barcode information as XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a temporary folder for the sample image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeReadDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string bmpPath = Path.Combine(tempDir, "datamatrix.bmp");

        // Generate a DataMatrix barcode and save it as BMP
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            generator.Save(bmpPath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image was created
        if (!File.Exists(bmpPath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read the barcode from the BMP file, targeting only DataMatrix symbology
        using (var reader = new BarCodeReader(bmpPath, DecodeType.DataMatrix))
        {
            // Perform the recognition
            reader.ReadBarCodes();

            // Build an XML document with the recognition results
            var root = new XElement("Barcodes");
            foreach (var result in reader.FoundBarCodes)
            {
                var barcodeElement = new XElement("Barcode",
                    new XElement("CodeTypeName", result.CodeTypeName),
                    new XElement("CodeText", result.CodeText));
                root.Add(barcodeElement);
            }

            var document = new XDocument(root);
            Console.WriteLine(document);
        }

        // Clean up temporary files
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failure should not crash the demo
        }
    }
}