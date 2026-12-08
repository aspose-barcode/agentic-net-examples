// Title: Load, modify, and export barcode configuration via XML
// Description: Demonstrates loading a barcode generator configuration from an XML file, changing the bar (foreground) color, and saving the updated configuration back to XML.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It showcases the use of BarcodeGenerator, EncodeTypes, and related parameter classes to export and import barcode settings as XML. Typical use cases include persisting barcode layouts, batch editing configurations, and integrating barcode settings with external systems. Developers often need to programmatically adjust visual properties like colors before re‑using the configuration.
// Prompt: Write a script that loads barcode configurations from XML, modifies the foreground color, and re‑exports them.
// Tags: barcode symbology, configuration, xml, export, import, color, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that shows how to export a barcode generator configuration to XML,
/// modify the bar color, and re‑export the updated configuration.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary working directory, generates a sample barcode,
    /// exports its configuration, imports it back, changes the bar color, and saves the
    /// modified configuration.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the original and modified XML configurations
        string originalXml = Path.Combine(workDir, "original_config.xml");
        string modifiedXml = Path.Combine(workDir, "modified_config.xml");

        // Step 1: Create a sample barcode generator and export its configuration to XML
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Optional: set an initial foreground (bar) color
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Export the current configuration to an XML file
            generator.ExportToXml(originalXml);
        }

        // Verify that the original XML file was created successfully
        if (!File.Exists(originalXml))
        {
            Console.WriteLine("Failed to create the original XML configuration.");
            return;
        }

        // Step 2: Import the configuration from XML, modify the foreground color, and re‑export
        using (var generator = BarcodeGenerator.ImportFromXml(originalXml))
        {
            // Change the bar (foreground) color to Red
            generator.Parameters.Barcode.BarColor = Color.Red;

            // Export the modified configuration to a new XML file
            generator.ExportToXml(modifiedXml);
        }

        // Verify that the modified XML file was saved successfully
        if (File.Exists(modifiedXml))
        {
            Console.WriteLine("Modified XML configuration saved successfully:");
            Console.WriteLine(modifiedXml);
        }
        else
        {
            Console.WriteLine("Failed to save the modified XML configuration.");
        }

        // Cleanup: optional removal of temporary files (comment out if inspection is needed)
        // File.Delete(originalXml);
        // File.Delete(modifiedXml);
        // Directory.Delete(workDir);
    }
}