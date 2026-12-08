// Title: Export GS1 Code128 Barcode Generator Settings to XML
// Description: Demonstrates how to generate a GS1 Code128 barcode and export its configuration to an XML file. Useful for persisting generator settings for later reuse.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration category, illustrating the use of BarcodeGenerator, EncodeTypes, and the ExportToXml method. Developers often need to save barcode generator parameters such as dimensions, symbology, and encoding options to XML for configuration management, automated testing, or deployment scenarios. The snippet shows typical steps: create a generator, adjust parameters, and export settings.
// Prompt: Export the GS1 Code128 generator settings to "gs1code128.xml".
// Tags: gs1code128, barcode, export, xml, aspose.barcode, generation, configuration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting GS1 Code128 barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, customizes X-dimension, and saves settings to XML.
    /// </summary>
    static void Main()
    {
        // Define the barcode text, including the GS1 Application Identifier (01) and a 14‑digit GTIN.
        string codeText = "(01)12345678901231";

        // Build the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.xml");

        // Initialize the barcode generator with GS1 Code128 symbology and the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Export the current generator configuration to the XML file.
            generator.ExportToXml(xmlPath);
        }

        // Output the location of the exported XML file for user confirmation.
        Console.WriteLine($"Generator settings exported to: {xmlPath}");
    }
}