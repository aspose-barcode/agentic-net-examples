// Title: Export and Reimport Barcode State via XML with Width Reduction Adjustment
// Description: Demonstrates exporting a barcode's configuration to XML, modifying the BarWidthReduction property, reimporting the state, and generating an updated barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It showcases key API classes such as BarcodeGenerator, ExportToXml, and ImportFromXml. Typical use cases include persisting barcode settings, batch editing configurations via XML, and regenerating barcodes after adjustments—common tasks for developers integrating dynamic barcode generation into applications.
// Prompt: Export barcode state to XML, change WidthReduction to 10 percent, re‑import, and generate updated barcode.
// Tags: barcode symbology, export, import, xml, widthreduction, aspose.barcode, code128, png

using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting a barcode's state to XML, editing the BarWidthReduction,
/// reimporting the modified state, and generating an updated barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export‑modify‑import workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory for all generated files.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the original barcode, the XML state, and the updated barcode.
        string originalImagePath = Path.Combine(outputDir, "original.png");
        string xmlPath = Path.Combine(outputDir, "state.xml");
        string updatedImagePath = Path.Combine(outputDir, "updated.png");

        // --------------------------------------------------------------------
        // Create the initial barcode, save it as PNG, and export its configuration to XML.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(originalImagePath, BarCodeImageFormat.Png);
            generator.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Load the exported XML and set BarWidthReduction to 10 percent.
        // If the element does not exist, add it under the <Barcode> node.
        // --------------------------------------------------------------------
        if (File.Exists(xmlPath))
        {
            XDocument doc = XDocument.Load(xmlPath);
            var reductionElement = doc.Descendants("BarWidthReduction").FirstOrDefault();

            if (reductionElement != null)
            {
                reductionElement.Value = "10";
            }
            else
            {
                var barcodeElement = doc.Descendants("Barcode").FirstOrDefault();
                if (barcodeElement != null)
                {
                    barcodeElement.Add(new XElement("BarWidthReduction", "10"));
                }
            }

            doc.Save(xmlPath);
        }
        else
        {
            Console.WriteLine("Exported XML file not found.");
            return;
        }

        // --------------------------------------------------------------------
        // Import the modified XML state and generate the updated barcode image.
        // --------------------------------------------------------------------
        using (var generator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            generator.Save(updatedImagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated files for user reference.
        // --------------------------------------------------------------------
        Console.WriteLine("Original barcode saved to: " + originalImagePath);
        Console.WriteLine("Modified XML saved to: " + xmlPath);
        Console.WriteLine("Updated barcode saved to: " + updatedImagePath);
    }
}