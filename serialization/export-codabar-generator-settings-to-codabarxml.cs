// Title: Export Codabar Generator Settings to XML
// Description: Demonstrates how to configure a Codabar barcode generator and export its settings to an XML file. Useful for persisting barcode configuration for later reuse.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to set up barcode parameters (such as X‑dimension, start/stop symbols, and checksum options) for the Codabar symbology and serialize them to XML. Developers working with barcode generation often need to save and reload generator configurations, and the BarcodeGenerator class together with its Parameters property provides the API for such tasks.
// Prompt: Export the Codabar generator settings to "codabar.xml".
// Tags: codabar, barcode, export, xml, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting Codabar barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Codabar generator, configures its parameters,
    /// and saves the configuration to "codabar.xml".
    /// </summary>
    static void Main()
    {
        // Build the full path for the output XML file in the current directory
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "codabar.xml");

        // Initialize the barcode generator with Codabar symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "A12345B"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Define start and stop symbols for Codabar
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;

            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Choose Mod10 as the checksum mode
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10;

            // Export the configured generator settings to the specified XML file
            generator.ExportToXml(xmlPath);
        }

        // Output the location of the exported XML file
        Console.WriteLine($"Codabar generator settings exported to: {xmlPath}");
    }
}