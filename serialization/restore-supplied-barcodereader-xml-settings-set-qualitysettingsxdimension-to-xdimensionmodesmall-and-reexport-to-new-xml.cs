// Title: Restore BarCodeReader XML Settings and Adjust XDimension
// Description: Demonstrates how to import existing BarCodeReader settings from an XML file, change the XDimension quality setting to Small, and export the modified configuration back to XML.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, showcasing how to persist and modify barcode reader settings using the BarCodeReader, BarcodeSettings, and QualitySettings classes. Typical use cases include saving default reader configurations, loading them at runtime, and adjusting quality parameters such as XDimension for different scanning environments. Developers often need to programmatically tweak these settings to optimize barcode detection performance across various devices.
// Prompt: Restore supplied BarCodeReader XML settings, set QualitySettings.XDimension to XDimensionMode.Small, and re-export to a new XML file.
// Tags: barcode, configuration, xml, qualitysettings, xdimension, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that restores BarCodeReader settings from an XML file,
/// changes the XDimension quality setting, and saves the modified settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a default settings XML if none exists,
    /// imports the settings, modifies the XDimension, and exports the updated XML.
    /// </summary>
    static void Main()
    {
        // Define paths for the input (original) and output (modified) XML files.
        string inputXml = Path.Combine(Path.GetTempPath(), "readerSettings.xml");
        string outputXml = Path.Combine(Path.GetTempPath(), "readerSettings_modified.xml");

        // Ensure an input XML exists; if not, create a default one with standard settings.
        if (!File.Exists(inputXml))
        {
            using (BarCodeReader writer = new BarCodeReader())
            {
                // Enable stripping of FNC characters and set a normal XDimension as baseline.
                writer.BarcodeSettings.StripFNC = true;
                writer.QualitySettings.XDimension = XDimensionMode.Normal;

                // Export the default configuration to an XML file.
                writer.ExportToXml(inputXml);
            }

            Console.WriteLine($"Created default settings XML at: {inputXml}");
        }

        // Import the existing settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(inputXml))
        {
            // Modify the XDimension quality setting to Small for higher density scanning.
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Export the modified configuration to a new XML file.
            reader.ExportToXml(outputXml);
        }

        Console.WriteLine($"Modified settings exported to: {outputXml}");
    }
}