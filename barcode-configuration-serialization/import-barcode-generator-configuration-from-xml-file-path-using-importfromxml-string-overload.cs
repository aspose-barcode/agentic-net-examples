// Title: Import barcode generator configuration from XML file
// Description: Demonstrates exporting a barcode generator's settings to an XML file and then importing that configuration to generate a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It shows how to use BarcodeGenerator.ExportToXml and BarcodeGenerator.ImportFromXml to persist and reuse barcode settings. Developers working with dynamic barcode generation often need to store generator parameters, share them across services, or apply predefined configurations, making these APIs essential for configuration‑driven barcode creation.
// Prompt: Import barcode generator configuration from an XML file path using ImportFromXml(string) overload.
// Tags: barcode, configuration, xml, import, export, qrcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting a barcode generator's configuration to XML and importing it to create a barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working directory for the demo files
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define paths for the XML configuration file and the resulting barcode image
        string xmlPath = Path.Combine(workDir, "generatorConfig.xml");
        string outputPath = Path.Combine(workDir, "generatedBarcode.png");

        // --------------------------------------------------------------------
        // Export phase: configure a BarcodeGenerator and save its settings to XML
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Adjust the X‑dimension (module size) of the QR code
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Persist the current configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Import phase: load the saved configuration and generate the barcode image
        // --------------------------------------------------------------------
        using (BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the generated barcode as a PNG image
            importedGenerator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine($"XML configuration saved to: {xmlPath}");
        Console.WriteLine($"Barcode image generated at: {outputPath}");
    }
}