// Title: Load and Modify Barcode Generator Settings via XML
// Description: Demonstrates loading barcode generator settings from an XML file, changing the XDimension property, and saving the updated configuration back to XML.
// Category-Description: This example belongs to the Aspose.BarCode settings management category. It showcases the use of BarcodeGenerator, its Parameters.Barcode properties, and the ExportToXml / ImportFromXml methods to persist and modify barcode configuration. Typical scenarios include batch processing of barcode settings, dynamic adjustments of visual parameters, and integration with external configuration files. Developers often need to read, tweak, and re‑save barcode settings without recreating generators from scratch.
// Prompt: Load barcode settings from an XML file, modify XDimension, and re‑save the updated XML.
// Tags: barcode, symbology, xml, settings, xdimension, export, import, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that exports barcode generator settings to XML,
/// modifies the XDimension value, and re‑exports the updated settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export‑modify‑import workflow.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the original and updated XML configuration files
        string xmlPath = Path.Combine(tempFolder, "generator.xml");
        string updatedXmlPath = Path.Combine(tempFolder, "generator_updated.xml");

        // Step 1: Create a barcode generator, set an initial XDimension, and export its settings to XML
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            generator.Parameters.Barcode.XDimension.Point = 2f; // initial XDimension (2 points)
            generator.ExportToXml(xmlPath);
            Console.WriteLine($"Original settings exported to: {xmlPath}");
        }

        // Step 2: Import the previously saved settings, modify XDimension, and export to a new XML file
        using (var loadedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            loadedGenerator.Parameters.Barcode.XDimension.Point = 4f; // updated XDimension (4 points)
            loadedGenerator.ExportToXml(updatedXmlPath);
            Console.WriteLine($"Modified settings exported to: {updatedXmlPath}");
        }

        // Optional clean‑up: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}