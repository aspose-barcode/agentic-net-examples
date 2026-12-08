// Title: Export Code39FullASCII Generator Settings to XML
// Description: Demonstrates how to export the configuration of a Code39FullASCII barcode generator to an XML file, useful for persisting or sharing barcode settings.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes to create barcodes and then export their parameters via ExportToXml. Typical use cases include saving generator configurations for later reuse, version control, or deployment across environments. Developers working with barcode creation often need to serialize settings for consistency and automation.
// Prompt: Export the Code39Extended generator settings to "code39ext.xml".
// Tags: barcode, code39, export, xml, generator, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting Code39FullASCII barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, optionally configures a parameter, and writes its settings to an XML file.
    /// </summary>
    static void Main()
    {
        // Path of the output XML file
        string xmlPath = "code39ext.xml";

        // Initialize generator with Code39FullASCII symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Optional: adjust X-dimension (module width) to 0.5 points
            generator.Parameters.Barcode.XDimension.Point = 0.5f;

            // Export the current generator configuration to the specified XML file
            generator.ExportToXml(xmlPath);
        }

        // Inform the user that the export succeeded
        Console.WriteLine($"Exported Code39FullASCII generator settings to \"{xmlPath}\"");
    }
}