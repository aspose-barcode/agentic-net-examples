// Title: Codabar Barcode Start Symbol Modification via XML Export/Import
// Description: This example generates a Codabar barcode, saves its image, exports the generation state to XML, edits the start symbol, and re‑imports the XML to create a barcode with a new start character.
// Category-Description: Aspose.BarCode generation examples showing how to persist and modify barcode settings using XML. The example uses BarcodeGenerator, ExportToXml, and ImportFromXml to adjust properties such as CodabarStartSymbol. Developers working with barcode customization, state persistence, or batch processing can reference this pattern for editing barcode parameters without recreating the generator from scratch.
// Prompt: Generate a barcode, export its XML, edit CodabarStartSymbol attribute, and re‑import to change start character.
// Tags: codabar, barcode generation, xml export, xml import, start symbol, aspose.barcode, csharp

using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode, exporting its generation state to XML,
/// editing the start symbol, and re‑importing to produce a modified barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the barcode generation, XML manipulation, and re‑generation steps.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for all generated files
        string workDir = Path.Combine(Path.GetTempPath(), "CodabarDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the original image, XML state, and modified image
        string imagePathOriginal = Path.Combine(workDir, "codabar_original.png");
        string xmlPath = Path.Combine(workDir, "codabar_state.xml");
        string imagePathModified = Path.Combine(workDir, "codabar_modified.png");

        // 1. Generate a Codabar barcode with default start/stop symbols (A) and save the image
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "A123456A"))
        {
            generator.Save(imagePathOriginal, BarCodeImageFormat.Png);

            // Export the generator's internal state to an XML file for later editing
            generator.ExportToXml(xmlPath);
        }

        // 2. Load the exported XML, locate the StartSymbol element, and change its value to "C"
        if (File.Exists(xmlPath))
        {
            XDocument doc = XDocument.Load(xmlPath);
            var startSymbolElem = doc.Descendants("StartSymbol").FirstOrDefault();
            if (startSymbolElem != null)
            {
                startSymbolElem.Value = "C";
            }
            else
            {
                Console.WriteLine("StartSymbol element not found in XML.");
            }
            doc.Save(xmlPath);
        }
        else
        {
            Console.WriteLine("XML file not found: " + xmlPath);
            return;
        }

        // 3. Import the modified XML back into a BarcodeGenerator and save the new barcode image
        using (var generatorModified = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            generatorModified.Save(imagePathModified, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine("Original barcode image: " + imagePathOriginal);
        Console.WriteLine("Modified barcode image: " + imagePathModified);
        Console.WriteLine("XML state file: " + xmlPath);
    }
}