// Title: Read DataMatrix barcode from BMP and export results to XML
// Description: Generates a DataMatrix barcode image in BMP format, reads it using BarCodeReader limited to DataMatrix symbology, and writes the detection results to an XML file.
// Category-Description: This example demonstrates core Aspose.BarCode operations: barcode generation (BarcodeGenerator), barcode recognition (BarCodeReader), and result serialization to XML. It focuses on configuring the reader for a specific symbology (DataMatrix) using DecodeType, a common scenario when developers need to process images containing known barcode types and export findings for downstream systems.
// Prompt: Create BarCodeReader with BMP file, assign MultiDecodeType DataMatrix only, read barcodes, write XML.
// Tags: datamatrix, barcode, generation, recognition, bmp, xml, aspose.barcode, multidecodetype, decode

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a DataMatrix barcode, reading it from a BMP file,
/// and exporting the recognition results to an XML document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary files, generates a barcode,
    /// reads it with a DataMatrix‑only decoder, and saves the results as XML.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated BMP image and the output XML file
        string bmpPath = Path.Combine(tempFolder, "datamatrix.bmp");
        string xmlPath = Path.Combine(tempFolder, "result.xml");

        // Generate a DataMatrix barcode and save it as a BMP image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(bmpPath, BarCodeImageFormat.Bmp);
        }

        // Verify that the BMP file was created successfully
        if (!File.Exists(bmpPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read barcodes from the BMP file, restricting decoding to DataMatrix only
        using (BarCodeReader reader = new BarCodeReader(bmpPath, DecodeType.DataMatrix))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build an XML document to hold the recognition results
            XDocument doc = new XDocument(
                new XElement("Barcodes",
                    new XElement("SourceFile", bmpPath),
                    new XElement("Count", results.Length),
                    new XElement("Results", null) // Placeholder; actual result elements added later
                )
            );

            // Populate the <Results> element with individual barcode entries
            XElement resultsElement = doc.Root.Element("Results");
            foreach (BarCodeResult result in results)
            {
                resultsElement.Add(
                    new XElement("BarCode",
                        new XElement("CodeType", result.CodeTypeName),
                        new XElement("CodeText", result.CodeText)
                    )
                );
            }

            // Save the XML document to the specified file
            doc.Save(xmlPath);
        }

        // Output the locations of the generated files
        Console.WriteLine($"Barcode image saved to: {bmpPath}");
        Console.WriteLine($"Recognition results written to XML: {xmlPath}");
    }
}