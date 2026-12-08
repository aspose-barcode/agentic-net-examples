// Title: Export PDF417 Barcode Generator Settings to XML
// Description: Demonstrates how to export the configuration of a PDF417 barcode generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure a BarcodeGenerator (key class) for PDF417 symbology, adjust its parameters, and persist those settings to an XML document. Typical use cases include saving barcode layout configurations for reuse, version control, or sharing across applications. Developers working with barcode generation often need to export and import settings to streamline deployment and maintain consistency.
// Prompt: Export the PDF417 generator settings to "pdf417.xml".
// Tags: pdf417, barcode, export, xml, settings, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a PDF417 barcode generator,
/// customizes several parameters, and exports the configuration to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a PDF417 barcode configuration and writes it to "pdf417.xml".
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417.xml");

        // Initialize a PDF417 barcode generator with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleCode"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure PDF417-specific parameters.
            generator.Parameters.Barcode.Pdf417.Columns = 3;      // Number of columns in the symbol.
            generator.Parameters.Barcode.Pdf417.Rows = 6;         // Number of rows in the symbol.
            generator.Parameters.Barcode.Pdf417.AspectRatio = 4; // Aspect ratio of the barcode.

            // Export the current generator settings to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the XML file has been saved.
        Console.WriteLine($"PDF417 generator settings exported to: {xmlPath}");
    }
}