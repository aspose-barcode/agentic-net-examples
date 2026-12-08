// Title: Export Barcode Generator Configuration to XML Using Aspose.BarCode
// Description: Demonstrates creating a QR barcode, exporting its generator settings to an XML file, and re‑importing the configuration to generate a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, showcasing how to persist and reuse barcode generator settings via XML. It uses key API classes such as BarcodeGenerator, ExportToXml, and ImportFromXml. Typical use cases include saving generator parameters for later reuse, batch processing, and sharing configurations across applications. Developers often need to store settings in a configurable location, read them at runtime, and apply them to generate barcodes consistently.
// Prompt: Design a configuration file that specifies the default XML export directory and integrates it with ExportToXml calls.
// Tags: barcode symbology, export, xml, configuration, aspose.barcode, generation, import

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR barcode, exports its generator configuration to XML,
/// and then imports the configuration to generate a barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Handles configuration file creation, barcode generation,
    /// XML export/import, and image saving.
    /// </summary>
    static void Main()
    {
        // Define the path to the simple text configuration file.
        string configPath = Path.Combine(Directory.GetCurrentDirectory(), "barcodeConfig.txt");

        // Create a default configuration file if it does not already exist.
        if (!File.Exists(configPath))
        {
            string defaultExportDir = Path.Combine(Directory.GetCurrentDirectory(), "ExportXml");
            File.WriteAllText(configPath, $"ExportDirectory={defaultExportDir}");
        }

        // Read the ExportDirectory value from the configuration file.
        string exportDir = null;
        foreach (string line in File.ReadAllLines(configPath))
        {
            if (line.StartsWith("ExportDirectory=", StringComparison.OrdinalIgnoreCase))
            {
                exportDir = line.Substring("ExportDirectory=".Length);
                break;
            }
        }

        // Validate that the export directory was defined.
        if (string.IsNullOrEmpty(exportDir))
        {
            Console.WriteLine("ExportDirectory not defined in configuration.");
            return;
        }

        // Ensure the export directory exists on disk.
        if (!Directory.Exists(exportDir))
        {
            Directory.CreateDirectory(exportDir);
        }

        // Path for the exported XML configuration file.
        string xmlFilePath = Path.Combine(exportDir, "generatorConfig.xml");

        // Generate a QR barcode and export its generator state to XML.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.ExportToXml(xmlFilePath);
            Console.WriteLine($"Generator state exported to: {xmlFilePath}");
        }

        // Import the generator state from the XML file and create a barcode image.
        if (File.Exists(xmlFilePath))
        {
            using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlFilePath))
            {
                string imagePath = Path.Combine(exportDir, "generated.png");
                importedGenerator.Save(imagePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode image generated at: {imagePath}");
            }
        }
        else
        {
            Console.WriteLine("Exported XML file not found for import.");
        }
    }
}