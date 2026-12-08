// Title: Export Han Xin Barcode Generator Settings to XML
// Description: Demonstrates how to export the configuration of a Han Xin barcode generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure a BarcodeGenerator for the Han Xin symbology, adjust its specific parameters, and persist those settings to an XML file. Developers working with barcode creation often need to save and reuse generator configurations; the key API classes involved are BarcodeGenerator, EncodeTypes, and the HanXin parameter set. Typical use cases include batch processing, configuration versioning, and integration with external systems that consume XML settings.
// Prompt: Export the Han Xin generator settings to "hanxin.xml".
// Tags: barcode, hanxin, export, xml, aspose.barcode, generation, symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Han Xin barcode generator,
/// configures its specific settings, and exports those settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Han Xin barcode configuration
    /// and writes the settings to "hanxin.xml" in the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "hanxin.xml");

        // Create a BarcodeGenerator for the Han Xin symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Configure Han Xin specific parameters.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;      // Automatic encoding mode selection.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version24;    // Set the barcode version.
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;    // Define the error correction level.

            // Export the configured generator settings to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the XML file has been saved.
        Console.WriteLine($"Han Xin generator settings exported to: {xmlPath}");
    }
}