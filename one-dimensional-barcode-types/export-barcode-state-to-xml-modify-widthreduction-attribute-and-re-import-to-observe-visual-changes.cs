// Title: Export and Reimport Barcode Generator State via XML to Adjust Bar Width Reduction
// Description: Demonstrates exporting a barcode generator's state to XML, editing the BarWidthReduction attribute, and reimporting to produce a modified barcode image.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showcasing how to persist a BarcodeGenerator's configuration using ExportToXml, modify the XML (e.g., BarWidthReduction), and restore it with ImportFromXml. Developers often need to store, share, or programmatically adjust barcode settings across environments; key classes include BarcodeGenerator, BarCodeImageFormat, and XDocument for XML manipulation.
// Prompt: Export barcode state to XML, modify WidthReduction attribute, and re‑import to observe visual changes.
// Tags: barcode, symbology, export, import, xml, barwidthreduction, aspose.barcode, code128, png

using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates exporting a barcode generator's state to XML, modifying the BarWidthReduction attribute,
/// and re‑importing the state to generate a barcode with altered visual characteristics.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export‑modify‑import workflow and saves the resulting images.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary working directory for all generated files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the original barcode image, the modified image, and the XML state file.
        string originalImagePath = Path.Combine(workDir, "Original.png");
        string modifiedImagePath = Path.Combine(workDir, "Modified.png");
        string xmlPath = Path.Combine(workDir, "GeneratorState.xml");

        // 1. Create a barcode generator with BarWidthReduction set to 0 (no reduction) and save the original image.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 0; // no reduction
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // 2. Export the generator's current state to an XML file.
            generator.ExportToXml(xmlPath);
        }

        // 3. Load the exported XML, locate the BarWidthReduction element, and change its value to 4 pixels.
        if (File.Exists(xmlPath))
        {
            XDocument doc = XDocument.Load(xmlPath);
            var reductionElement = doc.Descendants("BarWidthReduction").FirstOrDefault();
            if (reductionElement != null)
            {
                reductionElement.Value = "4";
                doc.Save(xmlPath);
            }
            else
            {
                Console.WriteLine("BarWidthReduction element not found in XML.");
                return;
            }
        }
        else
        {
            Console.WriteLine("Exported XML file not found.");
            return;
        }

        // 4. Import the modified generator state from XML and generate a new barcode image reflecting the change.
        using (BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            importedGenerator.Save(modifiedImagePath, BarCodeImageFormat.Png);
        }

        // 5. Output the locations of the generated files for verification.
        Console.WriteLine("Original barcode saved to: " + originalImagePath);
        Console.WriteLine("Modified barcode (with BarWidthReduction=4) saved to: " + modifiedImagePath);
        Console.WriteLine("XML state file: " + xmlPath);
    }
}