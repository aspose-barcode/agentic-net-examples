// Title: Serialize BarCodeReader Settings to XML MemoryStream
// Description: Demonstrates how to configure a BarCodeReader, enable StripFNC, set XDimension, and serialize its settings to an XML document stored in a MemoryStream.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It shows how to use the BarCodeReader, BarcodeSettings, and QualitySettings classes to adjust reader behavior, then persist those settings with ExportToXml. Typical scenarios include saving reader configurations for later reuse, sharing settings across services, or debugging. Developers working with barcode recognition often need to serialize and deserialize reader configurations to ensure consistent processing across environments.
// Prompt: Serialize BarCodeReader configuration with StripFNC and XDimension into an XML MemoryStream.
// Tags: barcode, serialization, xml, memorystream, aspose.barcode, configuration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that configures a <see cref="BarCodeReader"/>, enables StripFNC,
/// sets a small XDimension, and serializes the configuration to an XML <see cref="MemoryStream"/>.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs configuration, serialization, and console output.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a BarCodeReader instance and configure its settings
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Enable stripping of FNC characters from the decoded result
            reader.BarcodeSettings.StripFNC = true;

            // Set the X‑dimension (module width) to the small predefined mode
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Serialize the configured reader to an in‑memory XML stream
            using (MemoryStream ms = new MemoryStream())
            {
                reader.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading

                // Read the XML content from the memory stream
                using (StreamReader sr = new StreamReader(ms))
                {
                    string xml = sr.ReadToEnd();

                    // Write the serialized XML to the console
                    Console.WriteLine("Serialized BarCodeReader configuration:");
                    Console.WriteLine(xml);
                }
            }
        }
    }
}