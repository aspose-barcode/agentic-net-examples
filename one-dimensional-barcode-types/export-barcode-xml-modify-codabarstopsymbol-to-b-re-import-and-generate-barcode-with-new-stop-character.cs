// Title: Export Codabar barcode to XML, modify stop symbol, and regenerate
// Description: Demonstrates exporting a Codabar barcode configuration to XML, changing the stop character from 'A' to 'B', re‑importing the XML, and generating a new barcode image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and configuration category. It showcases the use of BarcodeGenerator, XML export/import, and Codabar-specific parameters such as StartSymbol and StopSymbol. Developers working with barcode customization, configuration persistence, or batch processing often need to modify barcode settings via XML and regenerate images.
// Prompt: Export barcode XML, modify CodabarStopSymbol to B, re‑import, and generate barcode with new stop character.
// Tags: codabar, barcode, xml, export, import, stop-symbol, aspose.barcode, generation

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Codabar barcode, exports its configuration to XML,
/// modifies the stop symbol, re‑imports the configuration, and generates a new barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the full workflow of export‑modify‑import for a Codabar barcode.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory for all generated files.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Define file paths for the initial barcode, the final barcode, and the XML configuration.
        string initialImagePath = Path.Combine(outputDir, "initial.png");
        string finalImagePath   = Path.Combine(outputDir, "final.png");
        string xmlPath          = Path.Combine(outputDir, "barcode.xml");

        // --------------------------------------------------------------------
        // Create the initial Codabar barcode with default start/stop symbols (A).
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol  = CodabarSymbol.A;

            // Save the barcode image and export its configuration to XML.
            generator.Save(initialImagePath, BarCodeImageFormat.Png);
            generator.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Load the exported XML and change the stop symbol from 'A' to 'B'.
        // --------------------------------------------------------------------
        if (File.Exists(xmlPath))
        {
            XDocument doc = XDocument.Load(xmlPath);

            // Try to locate the <StopSymbol> element (case‑insensitive).
            var stopElement = doc.Descendants()
                                 .FirstOrDefault(e => e.Name.LocalName.Equals("StopSymbol", StringComparison.OrdinalIgnoreCase));

            if (stopElement != null)
            {
                stopElement.Value = "B";
            }
            else
            {
                // Fallback: some versions may use <CodabarStopSymbol>.
                var altElement = doc.Descendants()
                                    .FirstOrDefault(e => e.Name.LocalName.Equals("CodabarStopSymbol", StringComparison.OrdinalIgnoreCase));
                if (altElement != null)
                {
                    altElement.Value = "B";
                }
                else
                {
                    Console.WriteLine("Stop symbol element not found in XML. No changes applied.");
                }
            }

            // Persist the modified XML back to disk.
            doc.Save(xmlPath);
        }
        else
        {
            Console.WriteLine("XML file not found. Exiting.");
            return;
        }

        // --------------------------------------------------------------------
        // Import the modified XML configuration and generate the barcode with the new stop symbol.
        // --------------------------------------------------------------------
        using (var generatorModified = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            generatorModified.Save(finalImagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Output the locations of the generated files for verification.
        // --------------------------------------------------------------------
        Console.WriteLine($"Initial barcode saved to: {initialImagePath}");
        Console.WriteLine($"Modified barcode saved to: {finalImagePath}");
        Console.WriteLine($"XML configuration file: {xmlPath}");
    }
}