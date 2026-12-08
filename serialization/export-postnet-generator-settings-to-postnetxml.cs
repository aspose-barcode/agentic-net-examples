// Title: Export Postnet barcode generator settings to XML
// Description: Demonstrates how to export the configuration of a Postnet barcode generator to an XML file. Useful for persisting settings for later reuse.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with the BarcodeGenerator class to configure and serialize barcode settings. Typical use cases include saving generator configurations, sharing them across applications, or version‑controlling barcode parameters. Developers often need to export or import generator settings using ExportToXml and LoadFromXml methods.
// Prompt: Export the Postnet generator settings to "postnet.xml".
// Tags: postnet, barcode, export, xml, aspose.barcode, generation, settings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Postnet barcode generator and exports its settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a Postnet barcode and saves the generator configuration to "postnet.xml".
    /// </summary>
    static void Main()
    {
        // Build the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "postnet.xml");

        // Initialize a BarcodeGenerator for the Postnet symbology with sample data "123456".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Postnet, "123456"))
        {
            // Export the generator's current settings to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the XML file has been saved.
        Console.WriteLine($"Postnet generator settings exported to: {xmlPath}");
    }
}