// Title: Export BarCodeReader Settings to XML
// Description: Demonstrates how to export a BarCodeReader's configuration, including StripFNC and XDimensionMode, to a local XML file.
// Category-Description: This example belongs to the Aspose.BarCode settings management category. It shows how to use the BarCodeReader class together with its BarcodeSettings and QualitySettings objects to modify reader behavior and persist those settings via ExportToXml. Typical scenarios include saving reader configurations for reuse across applications or environments, enabling developers to maintain consistent barcode recognition parameters without hard‑coding them each time.
/// Prompt: Export BarCodeReader settings with StripFNC=true and XDimensionMode.Small to a local XML file.
/// Tags: barcode, export, xml, settings, stripfnc, xdimensionmode, aspose.barcode, reader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides an entry point that exports BarCodeReader configuration to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Configures a BarCodeReader, sets specific properties, and writes the settings to an XML file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "readerSettings.xml");

        // Create a BarCodeReader instance within a using block to ensure proper disposal.
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Enable stripping of FNC characters during recognition.
            reader.BarcodeSettings.StripFNC = true;

            // Set the X‑dimension mode to Small for higher resolution handling.
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Export the configured settings to the specified XML file.
            reader.ExportToXml(outputPath);
        }

        // Inform the user where the settings file has been saved.
        Console.WriteLine($"BarCodeReader settings exported to: {outputPath}");
    }
}