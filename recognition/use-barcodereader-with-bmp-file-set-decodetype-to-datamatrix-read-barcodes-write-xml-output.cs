// Title: Read DataMatrix barcode from BMP and export results to XML
// Description: Generates a DataMatrix barcode, saves it as a BMP image, reads the barcode using BarCodeReader, and writes the recognition details to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create a barcode image, BarCodeReader with a specific DecodeType to extract barcode information, and how to serialize the results to XML. Developers working with barcode imaging, automated scanning, or data exchange often need to generate barcodes, read them from various image formats, and store the extracted data in structured formats for downstream processing.
// Prompt: Use BarCodeReader with BMP file, set DecodeType to DataMatrix, read barcodes, write XML output.
// Tags: datamatrix, barcode, generation, recognition, xml, bmp, aspose.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it from a BMP file,
/// and exporting the recognition results to an XML document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, recognition,
    /// and XML export workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to hold the sample image and output XML.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated BMP image and the resulting XML file.
        string imagePath = Path.Combine(tempFolder, "sample.bmp");
        string xmlPath = Path.Combine(tempFolder, "result.xml");

        // --------------------------------------------------------------------
        // Generate a DataMatrix barcode and save it as a BMP image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the module size (pixel dimension) for the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the barcode image in BMP format.
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read barcodes from the BMP file, restricting decoding to DataMatrix only.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Perform the recognition and obtain an array of results.
            var results = reader.ReadBarCodes();

            // Build an XML document that will hold the recognition details.
            var doc = new XDocument(
                new XElement("BarCodes",
                    new XAttribute("Source", imagePath),
                    new XAttribute("Count", results.Length),
                    new XAttribute("DecodeType", DecodeType.DataMatrix.ToString())
                )
            );

            // Iterate over each recognition result and populate the XML.
            foreach (var result in results)
            {
                var barcodeElement = new XElement("BarCode",
                    new XElement("CodeTypeName", result.CodeTypeName),
                    new XElement("CodeText", result.CodeText),
                    new XElement("ReadingQuality", result.ReadingQuality)
                );

                // If extended DataMatrix information is available, include it.
                if (result.Extended != null && result.Extended.DataMatrix != null)
                {
                    var ext = result.Extended.DataMatrix;
                    barcodeElement.Add(
                        new XElement("IsReaderProgramming", ext.IsReaderProgramming),
                        new XElement("StructuredAppendBarcodesCount", ext.StructuredAppendBarcodesCount),
                        new XElement("StructuredAppendBarcodeId", ext.StructuredAppendBarcodeId),
                        new XElement("StructuredAppendFileId", ext.StructuredAppendFileId)
                    );
                }

                // Append the barcode element to the root of the XML document.
                doc.Root.Add(barcodeElement);
            }

            // Save the XML document to the specified file path.
            doc.Save(xmlPath);
            Console.WriteLine($"Recognition results saved to: {xmlPath}");
        }
    }
}