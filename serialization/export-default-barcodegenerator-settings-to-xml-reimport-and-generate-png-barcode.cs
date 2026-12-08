// Title: Export and Re-import BarcodeGenerator Settings via XML to Create PNG Barcode
// Description: Demonstrates exporting the default settings of a BarcodeGenerator to an XML file, then importing those settings to generate a PNG barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration category. It showcases the use of BarcodeGenerator, ExportToXml, and ImportFromXml methods to persist and reuse barcode settings. Typical scenarios include saving configuration for later reuse, sharing settings across applications, or automating barcode creation pipelines. Developers often need to serialize generator settings, modify them externally, and recreate barcodes without redefining parameters in code.
/// Prompt: Export default BarcodeGenerator settings to XML, re-import, and generate a PNG barcode.
/// Tags: barcode symbology, export, import, xml, png, generation, aspose.barcode, barcodgenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of exporting a BarcodeGenerator's default settings to XML,
/// re-importing those settings, and generating a PNG barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export, import, and image generation workflow.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for output files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the exported XML and the resulting PNG image
        string xmlPath = Path.Combine(outputDir, "generatorSettings.xml");
        string pngPath = Path.Combine(outputDir, "barcodeFromXml.png");

        // Initialize a BarcodeGenerator with default settings (QR code, sample text)
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Export the current generator configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // Import the previously saved settings from XML and generate the barcode image
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the barcode as a PNG file
            importedGenerator.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine("XML settings saved to: " + xmlPath);
        Console.WriteLine("Barcode image generated at: " + pngPath);
    }
}