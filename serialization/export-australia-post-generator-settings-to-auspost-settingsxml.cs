// Title: Export Australia Post barcode generator settings to XML
// Description: Shows how to configure an Australia Post barcode generator and export its settings to an XML file for reuse or sharing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and generator parameters. Developers often need to persist barcode configuration, such as dimensions and encoding tables, to XML for later loading or distribution across applications. The snippet demonstrates typical setup and ExportToXml usage, useful for automation and CI pipelines.
// Prompt: Export the Australia Post generator settings to "auspost_settings.xml".
// Tags: australia post, export, xml, barcodegenerator, encode types, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting Australia Post barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode generator, configures settings, and exports them to XML.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the exported XML file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "auspost_settings.xml");

        // Sample Australia Post code text (FCC 62 with customer info).
        string codeText = "6201234567ASPOSE";

        // Initialize the barcode generator for Australia Post symbology with the sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Configure typical barcode parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;                     // Width of a single module.
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;                    // Height of the barcode bars.
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable; // Set encoding table.

            // Export the configured generator settings to an XML file.
            generator.ExportToXml(outputPath);
        }

        // Inform the user where the settings file has been saved.
        Console.WriteLine($"Australia Post generator settings exported to: {outputPath}");
    }
}