// Title: Serialize MacroPdf417 barcode generator to XML and regenerate PNG
// Description: Demonstrates how to configure a MacroPdf417 barcode, export its settings to XML, import the configuration, and generate PNG images while preserving macro properties.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It shows usage of BarcodeGenerator, EncodeTypes, and the ExportToXml/ImportFromXml methods to persist barcode configuration. Typical use cases include saving barcode settings for later reuse, sharing configurations across services, or version‑controlling barcode definitions. Developers often need to serialize generator parameters to XML, modify them, and recreate identical barcodes without losing macro‑specific attributes.
// Prompt: Serialize MacroPdf417 generator to XML, import, and generate PNG preserving all macro properties.
// Tags: macropdf417, barcode, serialization, xml, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MacroPdf417 barcode, serializes its configuration to XML,
/// imports the configuration, and generates PNG images while preserving all macro properties.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation, XML export/import,
    /// and image saving workflow.
    /// </summary>
    static void Main()
    {
        // Define a temporary working directory for all generated files
        string basePath = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo");
        Directory.CreateDirectory(basePath);

        // Paths for the original PNG, XML configuration, and the PNG generated from imported config
        string originalPng = Path.Combine(basePath, "Original.png");
        string xmlPath = Path.Combine(basePath, "GeneratorConfig.xml");
        string importedPng = Path.Combine(basePath, "Imported.png");

        // ------------------------------------------------------------
        // Create and configure a MacroPdf417 barcode generator
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Åspóse.Barcóde©"))
        {
            // Set visual and macro-specific parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.Pdf417.Columns = 4;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 20;

            // Save the barcode image generated with the current configuration
            generator.Save(originalPng, BarCodeImageFormat.Png);

            // Export the full generator configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // Import the previously saved configuration and generate a new image
        // ------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the barcode image generated from the imported configuration
            importedGenerator.Save(importedPng, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine("Original PNG: " + originalPng);
        Console.WriteLine("XML config: " + xmlPath);
        Console.WriteLine("Imported PNG: " + importedPng);
    }
}