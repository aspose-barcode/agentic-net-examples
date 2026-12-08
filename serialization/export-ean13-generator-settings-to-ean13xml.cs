// Title: Export EAN13 Barcode Generator Settings to XML
// Description: Demonstrates how to configure an EAN13 barcode generator and export its settings to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to work with the BarcodeGenerator class, adjust generation parameters, and persist those settings via ExportToXml. Typical use cases include saving barcode configuration for reuse, auditing, or sharing across applications. Developers often need to programmatically export and import generator settings to streamline barcode creation workflows.
// Prompt: Export the EAN13 generator settings to "ean13.xml".
// Tags: ean13, barcode, export, xml, generator, aspose.barcode, settings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example that creates an EAN13 barcode generator,
/// customizes its parameters, and exports the configuration to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates an EAN13 barcode configuration
    /// and writes the settings to "ean13.xml" in the current directory.
    /// </summary>
    static void Main()
    {
        // Define the barcode text (12 digits; checksum is calculated automatically)
        string codeText = "123456789012";

        // Initialize the barcode generator for the EAN13 symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN13, codeText))
        {
            // Optional: customize generation parameters
            generator.Parameters.Barcode.XDimension.Point = 0.5f;          // Width of the smallest bar
            generator.Parameters.Barcode.BarHeight.Point = 30f;          // Height of the barcode bars
            generator.Parameters.Barcode.Padding.Left.Point = 2f;        // Left padding
            generator.Parameters.Barcode.Padding.Right.Point = 2f;       // Right padding
            generator.Parameters.Barcode.Padding.Top.Point = 2f;         // Top padding
            generator.Parameters.Barcode.Padding.Bottom.Point = 2f;      // Bottom padding

            // Determine the full path for the output XML file
            string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13.xml");

            // Export the current generator settings to the XML file
            generator.ExportToXml(xmlPath);

            // Inform the user where the file was saved
            Console.WriteLine($"EAN13 generator settings exported to: {xmlPath}");
        }
    }
}