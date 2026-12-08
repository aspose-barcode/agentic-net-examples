// Title: Read GS1 Composite Barcode and Export Metadata to XML
// Description: Demonstrates how to load a GS1 Composite PNG image, decode its One‑D and Two‑D components, and save the extracted metadata to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.GS1CompositeBar to obtain detailed component information. Developers often need to extract individual symbology types and data from composite barcodes for inventory, logistics, or data‑exchange workflows, and then serialize the results for downstream processing.
/// Prompt: Read the GS1 Composite PNG, obtain OneDType, OneDCodeText, TwoDType, TwoDCodeText and write to XML.
/// Tags: barcode, gs1, composite, read, xml, aspose.barcode, barcodereader, decode

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a GS1 Composite barcode image, extracts component metadata,
/// and writes the information to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the PNG, decodes the barcode, and creates an XML document with the One‑D and Two‑D data.
    /// </summary>
    static void Main()
    {
        // Define input PNG file path and output XML file path
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "gs1composite.png");
        string outputXml = Path.Combine(Directory.GetCurrentDirectory(), "gs1composite.xml");

        // Verify that the input file exists
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Set decode type to GS1 Composite barcode
        BaseDecodeType decodeType = DecodeType.GS1CompositeBar;

        // Initialize the barcode reader with the image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputFile, decodeType))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Assuming the first result contains the needed composite data
            var result = results[0];
            var ext = result.Extended.GS1CompositeBar;

            // Extract One‑D and Two‑D component information, handling possible nulls
            string oneDType = ext.OneDType?.ToString() ?? string.Empty;
            string oneDCodeText = ext.OneDCodeText ?? string.Empty;
            string twoDType = ext.TwoDType?.ToString() ?? string.Empty;
            string twoDCodeText = ext.TwoDCodeText ?? string.Empty;

            // Build an XML document with the extracted metadata
            XDocument doc = new XDocument(
                new XElement("GS1Composite",
                    new XElement("OneD",
                        new XElement("Type", oneDType),
                        new XElement("CodeText", oneDCodeText)
                    ),
                    new XElement("TwoD",
                        new XElement("Type", twoDType),
                        new XElement("CodeText", twoDCodeText)
                    )
                )
            );

            // Save the XML document to the specified file
            doc.Save(outputXml);
            Console.WriteLine($"Metadata written to XML: {outputXml}");
        }
    }
}