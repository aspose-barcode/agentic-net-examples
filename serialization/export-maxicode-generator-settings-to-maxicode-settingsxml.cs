// Title: Export MaxiCode Generator Settings to XML
// Description: Demonstrates how to configure a MaxiCode barcode generator and export its settings to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific parameters. Developers often need to customize barcode appearance and behavior, then persist those settings for reuse or auditing. Exporting to XML provides a portable representation of the generator configuration.
// Prompt: Export the MaxiCode generator settings to "maxicode_settings.xml".
// Tags: maxicode, barcode, export, xml, settings, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that creates a MaxiCode barcode generator,
/// customizes its settings, and exports those settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Configures a MaxiCode generator with sample parameters and writes the configuration to "maxicode_settings.xml".
    /// </summary>
    static void Main()
    {
        // Initialize a MaxiCode generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample"))
        {
            // Adjust the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Set the MaxiCode mode (e.g., Mode4 for structured carrier messages)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Choose the encoding mode (Extended supports the full character set)
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Extended;

            // Define the aspect ratio for the barcode modules
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.5f;

            // Export the fully configured generator settings to an XML file
            generator.ExportToXml("maxicode_settings.xml");
        }

        // Inform the user that the export operation completed successfully
        Console.WriteLine("MaxiCode generator settings exported to maxicode_settings.xml");
    }
}