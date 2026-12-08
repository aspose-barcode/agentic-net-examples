// Title: Create default configuration for postal barcode generation
// Description: Demonstrates how to generate an XML configuration file that sets default XDimension, BarHeight, and FilledBars for postal barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode configuration and generation category. It shows how to use the BarcodeGenerator class together with its Parameters property to define default visual settings for postal symbologies such as Planet. Developers often need to create reusable configuration files to ensure consistent barcode appearance across applications, especially when dealing with postal standards that require specific dimensions and bar fill settings.
// Prompt: Create a configuration file that defines default XDimension, BarHeight, and FilledBars for all postal barcode operations.
// Tags: barcode, postal, configuration, xml, generation, aspose.barcode, xdimension, barheight, filledbars

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an XML configuration file that defines default barcode parameters
/// (XDimension, BarHeight, FilledBars) for postal barcode operations.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the configuration file and reports its location.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the configuration file.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeConfig");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the XML configuration file.
        string configPath = Path.Combine(outputDir, "PostalDefaults.xml");

        // Initialize a BarcodeGenerator for a postal symbology (Planet) with sample code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Disable exception throwing for incorrect code text (not needed for defaults).
            generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

            // Set default visual parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;   // Width of the smallest bar unit.
            generator.Parameters.Barcode.BarHeight.Pixels = 50f; // Height of the barcode bars.
            generator.Parameters.Barcode.FilledBars = true;      // Use filled bars instead of outlines.

            // Export the configured defaults to an XML file.
            generator.ExportToXml(configPath);
        }

        // Inform the user where the configuration file was created.
        Console.WriteLine($"Configuration file created at: {configPath}");
    }
}