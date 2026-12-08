// Title: Export RM4SCC Barcode Generator Settings to XML
// Description: Demonstrates how to export the configuration of an RM4SCC barcode generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration category. It shows how to create a BarcodeGenerator, adjust visual parameters, and persist those settings with ExportToXml. Developers working with barcode creation, especially RM4SCC symbology, often need to save and reuse generator configurations across applications or environments. Key API classes include BarcodeGenerator, EncodeTypes, and the Parameters property hierarchy.
// Prompt: Export the RM4SCC generator settings to "rm4scc.xml".
// Tags: rm4scc, barcode, export, xml, settings, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example that creates an RM4SCC barcode generator,
/// customizes its appearance, and exports the generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates an RM4SCC barcode configuration
    /// and writes the settings to "rm4scc.xml" in the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "rm4scc.xml");

        // Initialize a barcode generator for the RM4SCC symbology with sample text "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456"))
        {
            // Configure visual appearance: set module size, bar height, and enable filled bars.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.FilledBars = true;

            // Persist the current generator configuration to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the XML file has been saved.
        Console.WriteLine($"RM4SCC generator settings exported to: {xmlPath}");
    }
}