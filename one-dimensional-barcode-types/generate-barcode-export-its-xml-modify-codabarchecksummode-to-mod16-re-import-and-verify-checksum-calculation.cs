// Title: Codabar Barcode Generation, XML Export/Import, and Checksum Verification
// Description: Demonstrates how to generate a Codabar barcode with Mod16 checksum, export its configuration to XML, modify the checksum mode, re‑import the settings, and verify the checksum during decoding.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, export and edit its XML configuration, import the modified configuration, and use BarCodeReader to decode and validate checksum. Developers working with barcode symbologies, especially Codabar, often need to persist settings, adjust checksum modes, and confirm correct encoding/decoding. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, and related parameter classes.
// Prompt: Generate a barcode, export its XML, modify CodabarChecksumMode to Mod16, re‑import, and verify checksum calculation.
// Tags: codabar, checksum, xml, export, import, barcode generation, barcode recognition, aspose.barcode

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Codabar barcode, manipulates its XML configuration,
/// re‑imports the settings, and validates the checksum using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, XML export/import,
    /// and checksum verification workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for all generated files
        string tempDir = Path.Combine(Path.GetTempPath(), "CodabarDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "config.xml");
        string imgPath = Path.Combine(tempDir, "barcode.png");

        // ------------------------------------------------------------
        // 1. Generate a Codabar barcode with Mod16 checksum enabled
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "-12345-"))
        {
            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            // Set the specific checksum mode to Mod16
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Save the barcode image to a PNG file
            generator.Save(imgPath, BarCodeImageFormat.Png);
            // Export the current generator configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // 2. Modify the exported XML to ensure CodabarChecksumMode is Mod16
        // ------------------------------------------------------------
        XDocument doc = XDocument.Load(xmlPath);
        var checksumElem = doc.Descendants("CodabarChecksumMode").FirstOrDefault();
        if (checksumElem != null)
        {
            // Update existing element value
            checksumElem.Value = "Mod16";
        }
        else
        {
            // Add the element if it does not exist
            var codabarElem = doc.Descendants("Codabar").FirstOrDefault();
            if (codabarElem != null)
            {
                codabarElem.Add(new XElement("CodabarChecksumMode", "Mod16"));
            }
        }
        doc.Save(xmlPath);

        // ------------------------------------------------------------
        // 3. Import the modified configuration and generate a new barcode
        // ------------------------------------------------------------
        using (var genFromXml = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Write the barcode image to a memory stream (no file I/O needed)
            using (var ms = new MemoryStream())
            {
                genFromXml.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading

                // --------------------------------------------------------
                // 4. Decode the barcode and verify that the checksum is present
                // --------------------------------------------------------
                using (var reader = new BarCodeReader(ms, DecodeType.Codabar))
                {
                    var results = reader.ReadBarCodes();
                    if (results != null && results.Length > 0)
                    {
                        string codeText = results[0].CodeText;
                        Console.WriteLine($"Read CodeText: {codeText}");

                        // For Codabar, original data length is 7; checksum adds one character
                        bool hasChecksum = codeText.Length == 8;
                        Console.WriteLine($"Checksum present: {hasChecksum}");
                    }
                    else
                    {
                        Console.WriteLine("No barcode detected.");
                    }
                }
            }
        }

        // Optional cleanup: uncomment to delete temporary files after execution
        // Directory.Delete(tempDir, true);
    }
}