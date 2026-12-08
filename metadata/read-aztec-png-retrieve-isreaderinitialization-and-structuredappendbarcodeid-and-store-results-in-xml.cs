// Title: Read Aztec barcode metadata and export to XML
// Description: Demonstrates how to read an Aztec barcode from a PNG file, extract the IsReaderInitialization flag and StructuredAppendBarcodeId, and save them into an XML document.
// Category-Description: This example belongs to the Aspose.BarCode reading and metadata extraction category. It shows how to use BarCodeReader with DecodeType.Aztec, access extended Aztec properties via the Result.Extended.Aztec object, and serialize selected values to an XML file. Developers working with barcode scanning, data validation, or inventory systems often need to retrieve low‑level barcode attributes for further processing or reporting.
// Prompt: Read the Aztec PNG, retrieve IsReaderInitialization and StructuredAppendBarcodeId and store results in XML.
// Tags: aztec, barcode, read, metadata, xml, aspose.barcode, extended, isreaderinitialization, structuredappendbarcodeid

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads an Aztec barcode from an image,
/// extracts specific extended properties, and writes them to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output XML file paths.
        string imagePath = "aztec.png";
        string xmlPath = "AztecMetadata.xml";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Variables to hold extracted metadata.
        bool isReaderInit = false;
        int structuredAppendId = 0;
        bool resultFound = false;

        try
        {
            // Initialize the barcode reader for Aztec symbology.
            using (var reader = new BarCodeReader(imagePath, DecodeType.Aztec))
            {
                // Iterate through detected barcodes (expecting only one).
                foreach (var result in reader.ReadBarCodes())
                {
                    // Retrieve extended Aztec properties.
                    isReaderInit = result.Extended.Aztec.IsReaderInitialization;
                    structuredAppendId = result.Extended.Aztec.StructuredAppendBarcodeId;
                    resultFound = true;
                    break; // Stop after the first barcode.
                }
            }
        }
        catch (BarCodeException ex)
        {
            // Handle errors that occur during barcode reading.
            Console.WriteLine($"Error reading barcode: {ex.Message}");
            return;
        }

        // If no barcode was detected, inform the user and exit.
        if (!resultFound)
        {
            Console.WriteLine("No Aztec barcode detected.");
            return;
        }

        // Build an XML document containing the extracted metadata.
        var xml = new XElement("AztecMetadata",
            new XElement("IsReaderInitialization", isReaderInit),
            new XElement("StructuredAppendBarcodeId", structuredAppendId));

        try
        {
            // Save the XML document to the specified file.
            xml.Save(xmlPath);
            Console.WriteLine($"Metadata saved to {xmlPath}");
        }
        catch (Exception ex)
        {
            // Handle any errors that occur while writing the XML file.
            Console.WriteLine($"Error saving XML: {ex.Message}");
        }
    }
}