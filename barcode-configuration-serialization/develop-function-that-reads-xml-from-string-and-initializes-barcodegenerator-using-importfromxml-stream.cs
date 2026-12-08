// Title: Initialize BarcodeGenerator from XML string using ImportFromXml
// Description: Demonstrates reading barcode configuration XML from a string, creating a MemoryStream, and initializing a BarcodeGenerator via ImportFromXml. The example also shows exporting a generator's state to XML and re‑creating it.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on persisting and restoring barcode settings using XML. It highlights the ExportToXml and ImportFromXml APIs of the BarcodeGenerator class, which are commonly used for configuration backup, sharing settings across applications, or dynamic barcode creation scenarios. Developers working with QR codes, PDF417, or other symbologies often need to serialize generator parameters for later reuse.
// Prompt: Develop a function that reads XML from a string and initializes a BarcodeGenerator using ImportFromXml(Stream).
// Tags: barcode symbology, import, export, xml, aspose.barcode, generation, png, qr

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Sample program that exports a BarcodeGenerator's configuration to XML,
/// then recreates a new generator from that XML string using ImportFromXml.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an initial QR barcode generator,
    /// exports its configuration to an XML string, reloads a new generator from that XML,
    /// and saves the resulting barcode image to a temporary file.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Create an initial barcode generator with QR symbology.
        // ------------------------------------------------------------
        var originalGenerator = new BarcodeGenerator(EncodeTypes.QR, "SampleText");
        // Adjust the X-dimension (module size) for better visual quality.
        originalGenerator.Parameters.Barcode.XDimension.Pixels = 4f;

        // ------------------------------------------------------------
        // 2. Export the generator's state to an XML string.
        // ------------------------------------------------------------
        string xml;
        using (var exportStream = new MemoryStream())
        {
            // Serialize the generator configuration into the stream.
            originalGenerator.ExportToXml(exportStream);
            // Reset stream position to the beginning before reading.
            exportStream.Position = 0;
            using (var reader = new StreamReader(exportStream))
            {
                xml = reader.ReadToEnd();
            }
        }

        // ------------------------------------------------------------
        // 3. Load a new generator from the XML string.
        // ------------------------------------------------------------
        var loadedGenerator = LoadGeneratorFromXmlString(xml);

        // ------------------------------------------------------------
        // 4. Save the barcode image generated from the loaded state.
        // ------------------------------------------------------------
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_from_xml.png");
        loadedGenerator.Save(outputPath, BarCodeImageFormat.Png);

        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }

    /// <summary>
    /// Creates a BarcodeGenerator instance from an XML configuration string.
    /// The XML is converted to a UTF‑8 byte array, wrapped in a MemoryStream,
    /// and passed to BarcodeGenerator.ImportFromXml.
    /// </summary>
    /// <param name="xmlContent">The XML string containing barcode generator settings.</param>
    /// <returns>A new BarcodeGenerator initialized with the provided settings.</returns>
    static BarcodeGenerator LoadGeneratorFromXmlString(string xmlContent)
    {
        // Convert the XML string to a UTF‑8 encoded byte array.
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(xmlContent);
        using (var ms = new MemoryStream(bytes))
        {
            // ImportFromXml returns a new BarcodeGenerator instance based on the stream.
            return BarcodeGenerator.ImportFromXml(ms);
        }
    }
}