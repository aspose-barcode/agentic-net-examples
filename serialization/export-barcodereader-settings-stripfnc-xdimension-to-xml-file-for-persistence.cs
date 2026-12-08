// Title: Export BarCodeReader Settings to XML
// Description: Demonstrates configuring a BarCodeReader (enabling StripFNC and setting XDimension) and persisting those settings to an XML file for later reuse.
// Category-Description: This example belongs to the Aspose.BarCode reading configuration category, illustrating how to work with BarCodeReader, BarcodeSettings, and QualitySettings classes. Developers often need to save and reload reader configurations such as FNC stripping or X‑Dimension mode, especially in batch processing or when sharing settings across applications. The ExportToXml method provides a simple way to serialize these settings to a portable XML format.
// Prompt: Export BarCodeReader settings (StripFNC, XDimension) to an XML file for persistence.
// Tags: barcode, reader, export, xml, settings, stripfnc, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates exporting BarCodeReader configuration to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Configures a BarCodeReader, sets specific settings, and writes them to an XML file.
    /// </summary>
    static void Main()
    {
        // Define the output XML file path in the system's temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "readerSettings.xml");

        // Ensure the target directory exists before writing the file
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarCodeReader instance, configure its settings, and export them to XML
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Enable stripping of FNC characters during recognition
            reader.BarcodeSettings.StripFNC = true;

            // Set the X‑Dimension mode to Small for higher density barcodes
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Serialize the current reader configuration to the specified XML file
            reader.ExportToXml(outputPath);
        }

        // Inform the user where the settings file has been saved
        Console.WriteLine($"BarCodeReader settings exported to: {outputPath}");
    }
}