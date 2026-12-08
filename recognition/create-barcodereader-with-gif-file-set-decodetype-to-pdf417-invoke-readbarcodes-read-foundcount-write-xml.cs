// Title: Read PDF417 barcode from a GIF image and export results to XML
// Description: Demonstrates how to generate a sample GIF containing a PDF417 barcode, read it using BarCodeReader, and write the detection results to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings. It covers generating a barcode image, configuring the reader for PDF417, retrieving the found count, and exporting data via XmlWriter. Developers working with barcode scanning, format‑specific decoding, and result serialization will find this pattern useful.
// Prompt: Create BarCodeReader with GIF file, set DecodeType to PDF417, invoke ReadBarCodes, read FoundCount, write XML.
// Tags: pdf417, barcode, reading, xml, aspose.barcode, gif, decode

using System;
using System.IO;
using System.Xml;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a PDF417 barcode in a GIF file,
/// reads the barcode using <see cref="BarCodeReader"/>, and writes the results to an XML document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a temporary working directory.
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the path for the sample GIF image.
        string imagePath = Path.Combine(tempDir, "sample.gif");

        // Generate a sample GIF containing a PDF417 barcode if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
            {
                // Adjust the X‑dimension for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Save(imagePath, BarCodeImageFormat.Gif);
            }
        }

        // Set the decode type to PDF417 for the reader.
        BaseDecodeType decodeType = DecodeType.Pdf417;

        // Initialize the barcode reader with the image and decode type.
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform the barcode detection.
            var results = reader.ReadBarCodes();

            // Retrieve the number of barcodes found.
            int foundCount = reader.FoundCount;

            // Prepare the output XML file path.
            string xmlPath = Path.Combine(tempDir, "result.xml");

            // Write detection results to an XML document.
            using (var writer = XmlWriter.Create(xmlPath, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Barcodes");
                writer.WriteAttributeString("FoundCount", foundCount.ToString());

                foreach (var result in results)
                {
                    writer.WriteStartElement("Barcode");
                    writer.WriteElementString("CodeTypeName", result.CodeTypeName);
                    writer.WriteElementString("CodeText", result.CodeText);
                    writer.WriteEndElement(); // </Barcode>
                }

                writer.WriteEndElement(); // </Barcodes>
                writer.WriteEndDocument();
            }

            // Inform the user about the operation outcome.
            Console.WriteLine($"Found {foundCount} barcode(s). XML written to {xmlPath}");
        }
    }
}