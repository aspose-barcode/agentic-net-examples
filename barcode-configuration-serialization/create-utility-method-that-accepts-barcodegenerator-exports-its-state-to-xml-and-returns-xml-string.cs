// Title: Export BarcodeGenerator state to XML string
// Description: Demonstrates how to export the configuration and state of an Aspose.BarCode BarcodeGenerator to an XML string using the ExportToXml method.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category, illustrating how to persist a BarcodeGenerator's settings. It showcases the use of BarcodeGenerator, EncodeTypes, and the ExportToXml API to serialize barcode configuration for storage, debugging, or later reuse. Developers working with barcode generation often need to save and restore generator settings across sessions or environments.
// Prompt: Create a utility method that accepts a BarcodeGenerator, exports its state to XML, and returns the XML string.
// Tags: barcode symbology, export, xml, serialization, aspose.barcode, generator, configuration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting a BarcodeGenerator's configuration to an XML string.
/// </summary>
class Program
{
    /// <summary>
    /// Exports the internal state of the provided <see cref="BarcodeGenerator"/> to an XML string.
    /// </summary>
    /// <param name="generator">The barcode generator whose state will be serialized.</param>
    /// <returns>An XML representation of the generator's current configuration.</returns>
    static string ExportGeneratorStateToXml(BarcodeGenerator generator)
    {
        // Use a memory stream to capture the XML output from ExportToXml
        using (var ms = new MemoryStream())
        {
            // Serialize the generator's state into the memory stream
            generator.ExportToXml(ms);
            // Reset stream position to the beginning for reading
            ms.Position = 0;
            // Read the entire XML content as a string
            using (var reader = new StreamReader(ms))
            {
                return reader.ReadToEnd();
            }
        }
    }

    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures it, exports its state to XML, and writes the result to the console.
    /// </summary>
    static void Main()
    {
        // Initialize a BarcodeGenerator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Adjust a specific parameter (X-dimension) for demonstration purposes
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Export the generator's current configuration to an XML string
            string xml = ExportGeneratorStateToXml(generator);

            // Output the resulting XML to the console
            Console.WriteLine("Exported BarcodeGenerator XML:");
            Console.WriteLine(xml);
        }
    }
}