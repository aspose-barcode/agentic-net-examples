// Title: Export GS1 Code128 generator settings to XML
// Description: Demonstrates how to generate a GS1 Code128 barcode and export its configuration to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with GS1 Code128 symbology. It shows how to adjust barcode parameters such as X‑Dimension and then persist the generator settings via ExportToXml. Developers working with barcode creation, customization, and configuration storage commonly use the BarcodeGenerator class and its Parameters property to fine‑tune output and reuse settings across applications.
// Prompt: Export the GS1 Code128 generator settings to "gs1c128_settings.xml".
// Tags: gs1code128, barcode generation, export to xml, aspose.barcode, configuration, csharp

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
    /// Entry point that creates a GS1 Code128 generator, configures it, and saves its settings.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the exported XML settings file
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1c128_settings.xml");

        // Define the barcode text, including the GS1 Application Identifier (01) and GTIN
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with GS1 Code128 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Export the current generator configuration to the XML file
            generator.ExportToXml(xmlPath);
        }

        // Output the location of the exported settings file
        Console.WriteLine($"GS1 Code128 generator settings exported to: {xmlPath}");
    }
}