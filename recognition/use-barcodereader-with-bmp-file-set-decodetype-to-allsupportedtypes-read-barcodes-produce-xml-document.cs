// Title: Barcode reading from BMP and exporting results to XML
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode all supported barcode types from a BMP image and generate an XML report of the findings.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to work with the BarCodeReader class to process image files, configure DecodeType to AllSupportedTypes, and extract barcode data. Typical use cases include batch scanning of mixed symbology images and exporting results for downstream processing. Developers often need to read multiple barcode formats from a single image and produce structured output such as XML or JSON.
// Prompt: Use BarCodeReader with BMP file, set DecodeType to AllSupportedTypes, read barcodes, produce XML document.
// Tags: barcode, bmp, xml, decode, allsupportedtypes, barcodereader, aspose.barcode

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a barcode, reading it with BarCodeReader using AllSupportedTypes,
/// and exporting the recognition results to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a BMP barcode, decodes it, and writes an XML report.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory to hold generated files.
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the resulting XML document.
        string barcodePath = Path.Combine(workDir, "sample.bmp");
        string xmlPath = Path.Combine(workDir, "result.xml");

        // Generate a sample Code128 barcode and save it as a BMP image.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Configure the reader to detect all supported barcode types.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
        BarCodeResult[] results;

        // Read barcodes from the BMP file.
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            results = reader.ReadBarCodes();
        }

        // Build an XML document that summarizes the recognition results.
        var doc = new XDocument(
            new XElement("Barcodes",
                new XAttribute("SourceFile", barcodePath),
                new XAttribute("DetectedCount", results.Length),
                new XElement("Results",
                    from r in results
                    select new XElement("BarCode",
                        new XElement("CodeTypeName", r.CodeTypeName),
                        new XElement("CodeText", r.CodeText),
                        new XElement("ReadingQuality", r.ReadingQuality)
                    )
                )
            )
        );

        // Save the XML report to disk.
        doc.Save(xmlPath);

        // Output the locations of the generated files.
        Console.WriteLine($"Barcode image: {barcodePath}");
        Console.WriteLine($"Recognition XML: {xmlPath}");
    }
}