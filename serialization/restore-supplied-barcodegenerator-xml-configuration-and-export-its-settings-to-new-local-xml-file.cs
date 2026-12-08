// Title: Export BarcodeGenerator XML configuration to a new file
// Description: Demonstrates loading a BarcodeGenerator configuration from an XML file and exporting it to another XML file, useful for persisting or sharing barcode settings.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating how to import and export BarcodeGenerator settings using the ImportFromXml and ExportToXml APIs. Developers often need to programmatically read, modify, or duplicate barcode generation configurations for batch processing, deployment, or version control. The snippet shows typical usage of the BarcodeGenerator class for such tasks.
// Prompt: Restore a supplied BarcodeGenerator XML configuration and export its settings to a new local XML file.
// Tags: barcode, xml, import, export, configuration, aspose.barcode, generatortool

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates importing a BarcodeGenerator configuration from XML and exporting it to a new XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the input XML, validates its existence, imports the configuration, and exports it.
    /// </summary>
    static void Main()
    {
        // Determine full paths for input and output XML files based on the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "generatorConfig.xml");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "exportedConfig.xml");

        // Verify that the input XML file exists before attempting to import
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input XML file not found: {inputPath}");
            return;
        }

        try
        {
            // Import the BarcodeGenerator configuration from the XML file
            using (BarcodeGenerator generator = BarcodeGenerator.ImportFromXml(inputPath))
            {
                // Export the current configuration to a new XML file
                generator.ExportToXml(outputPath);
                Console.WriteLine($"Configuration exported to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during import or export
            Console.WriteLine($"Error processing XML: {ex.Message}");
        }
    }
}