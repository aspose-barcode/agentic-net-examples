// Title: Export GS1 DataMatrix Generator Settings to XML
// Description: Demonstrates how to export the configuration of a GS1 DataMatrix barcode generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to create a GS1 DataMatrix barcode, adjust its parameters, and persist the generator settings via ExportToXml. Developers working with barcode creation, especially GS1 DataMatrix, often need to save and reuse generator configurations for consistent output across applications.
// Prompt: Export the GS1 Data Matrix generator settings to "gs1datamatrix.xml".
// Tags: gs1, datamatrix, export, xml, generator, settings, barcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example that creates a GS1 DataMatrix barcode generator and exports its settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a GS1 DataMatrix barcode and saves the generator configuration.
    /// </summary>
    static void Main()
    {
        // Define the barcode text containing a 14‑digit GTIN (Application Identifier 01)
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator for GS1 DataMatrix with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Optional: modify generation parameters here (e.g., XDimension, margins, etc.)
            // Example: generator.Parameters.Barcode.XDimension.Point = 0.5f;

            // Determine the full path for the output XML file in the current working directory
            string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.xml");

            // Export the current generator settings to the XML file
            generator.ExportToXml(xmlPath);

            // Inform the user where the XML file has been saved
            Console.WriteLine($"GS1 DataMatrix generator settings exported to: {xmlPath}");
        }
    }
}