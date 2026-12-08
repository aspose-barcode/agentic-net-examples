// Title: Export Aztec barcode generator settings to XML
// Description: Demonstrates how to export the configuration of an Aztec barcode generator to an XML file, useful for persisting settings.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and Aztec-specific parameters. Developers often need to save and reuse barcode generator configurations for consistent output across applications, and exporting to XML provides a portable format for such settings.
// Prompt: Export the Aztec generator settings to "aztec_settings.xml".
// Tags: aztec, barcode, export, xml, settings, generation, aspose.barcode

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode generator,
/// configures specific Aztec parameters, and exports those settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates an Aztec barcode configuration and saves it as "aztec_settings.xml".
    /// </summary>
    static void Main()
    {
        // Initialize a barcode generator for the Aztec symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set Aztec-specific options: full‑range symbol mode and a custom error correction level.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            generator.Parameters.Barcode.Aztec.ErrorLevel = 23; // example error correction level (5‑95)

            // Define the module size (pixel dimension) for the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Export the current generator configuration to an XML file.
            generator.ExportToXml("aztec_settings.xml");

            // Inform the user that the export was successful.
            Console.WriteLine("Aztec generator settings exported to aztec_settings.xml");
        }
    }
}