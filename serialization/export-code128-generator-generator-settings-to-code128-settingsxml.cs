// Title: Export Code128 barcode generator settings to XML
// Description: Demonstrates how to export the configuration of a Code128 barcode generator to an XML file using Aspose.BarCode. This is useful for persisting generator settings for later reuse.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, showing how to work with the BarcodeGenerator class to customize barcode parameters and serialize them to XML. Typical use cases include saving preset barcode settings, sharing configurations across applications, or version‑controlling barcode generation parameters. Developers often need to adjust properties such as dimensions, fonts, or encoding options and then export or import them via XML.
// Prompt: Export the the Code128 generator generator settings to "code128_settings.xml".
// Tags: code128, barcode, export, xml, configuration, aspose.barcode, generator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode generator,
/// customizes its X-dimension, and exports the generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode generator,
    /// sets the X-dimension, and saves the configuration to "code128_settings.xml".
    /// </summary>
    static void Main()
    {
        // Build the full path for the output XML file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128_settings.xml");

        // Create a BarcodeGenerator for Code128 with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 2 points.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Export the current generator settings to the specified XML file.
            generator.ExportToXml(outputPath);
        }

        // Inform the user where the settings file has been saved.
        Console.WriteLine($"Code128 generator settings exported to: {outputPath}");
    }
}