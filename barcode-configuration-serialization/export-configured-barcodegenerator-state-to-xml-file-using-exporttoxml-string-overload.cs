// Title: Export BarcodeGenerator Configuration to XML
// Description: Demonstrates how to export a configured BarcodeGenerator instance to an XML file using the ExportToXml(string) overload.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters property to customize barcode appearance, then persists the entire generator state to XML. Developers working with barcode creation often need to save and reuse generator settings across applications or sessions, making ExportToXml a valuable tool for configuration serialization.
// Prompt: Export a configured BarcodeGenerator state to an XML file using ExportToXml(string) overload.
// Tags: barcode symbology, export, xml, configuration, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of exporting a configured BarcodeGenerator
/// to an XML file using the ExportToXml(string) method.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary output folder,
    /// configures a BarcodeGenerator, and saves its state to XML.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Prepare a temporary output directory for the generated XML file
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo");
        Directory.CreateDirectory(outputDir);
        string xmlPath = Path.Combine(outputDir, "generatorConfig.xml");

        // Create and configure a BarcodeGenerator for a QR code
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            // Set the module size (X dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure the font used for the human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Export the complete generator configuration to an XML file
            generator.ExportToXml(xmlPath);
            Console.WriteLine($"Barcode generator state exported to: {xmlPath}");
        }
    }
}