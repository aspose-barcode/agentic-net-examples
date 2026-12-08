// Title: Export Australia Post barcode generator settings to XML
// Description: Demonstrates configuring an Australia Post barcode generator and exporting its settings to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost, adjust common barcode parameters, apply Australia Post‑specific settings, and persist the configuration via ExportToXml. Developers working with postal barcode symbologies often need to fine‑tune dimensions and encoding tables, then share or reuse those settings across applications.
// Prompt: Export the Australia Post generator settings to "auspost.xml".
// Tags: australia post, barcode, export, xml, generator, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that creates an Australia Post barcode generator,
/// configures its parameters, and exports the configuration to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Configures a <see cref="BarcodeGenerator"/> for Australia Post,
    /// sets common and specific parameters, and writes the settings to "auspost.xml".
    /// </summary>
    static void Main()
    {
        // Output file name for the exported XML configuration
        string outputXml = "auspost.xml";

        // Sample data for an Australia Post barcode using CTable encoding
        string codeText = "6201234567ASPOSE";

        // Initialize the generator with the Australia Post symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Configure general barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = 4f;   // Width of a single module
            generator.Parameters.Barcode.BarHeight.Pixels = 50f; // Height of the barcode bars

            // Apply Australia Post‑specific encoding table (CTable)
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Export the fully configured generator settings to an XML file
            generator.ExportToXml(outputXml);
        }

        // Inform the user that the export operation completed successfully
        Console.WriteLine($"Australia Post generator settings exported to \"{outputXml}\".");
    }
}