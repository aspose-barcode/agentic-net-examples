// Title: Generate Multiple Barcodes from XML Configuration
// Description: Demonstrates how to serialize a list of barcode settings to an XML file, read them back, and generate corresponding barcode images using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with EncodeTypes, BarcodeGenerator, and image export. Typical use cases include batch barcode creation from external configuration sources such as XML, JSON, or databases. Developers often need to serialize settings, resolve symbology via reflection, and produce image files for downstream processing or reporting.
// Prompt: Use a single XML file to store an array of barcode configurations and load them sequentially.
// Tags: barcode, symbology, generation, xml, serialization, aspose.barcode, png

using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Represents a single barcode configuration that can be serialized to or deserialized from XML.
/// </summary>
public class BarcodeConfig
{
    /// <summary>
    /// The name of the symbology (e.g., "Code128", "QR", "DataMatrix").
    /// </summary>
    public string SymbologyName { get; set; }

    /// <summary>
    /// The text or data to encode in the barcode.
    /// </summary>
    public string CodeText { get; set; }
}

/// <summary>
/// Entry point of the example that demonstrates batch barcode generation from an XML configuration file.
/// </summary>
public class Program
{
    /// <summary>
    /// Serializes sample barcode configurations to XML, deserializes them, and generates barcode images sequentially.
    /// </summary>
    public static void Main()
    {
        // Determine a temporary file path for the XML configuration.
        string xmlPath = Path.Combine(Path.GetTempPath(), "barcodeConfigs.xml");

        // --------------------------------------------------------------------
        // Create sample barcode configurations to be saved.
        // --------------------------------------------------------------------
        var configsToSave = new List<BarcodeConfig>
        {
            new BarcodeConfig { SymbologyName = "Code128", CodeText = "Sample123" },
            new BarcodeConfig { SymbologyName = "QR", CodeText = "https://example.com" },
            new BarcodeConfig { SymbologyName = "DataMatrix", CodeText = "DM12345" }
        };

        // --------------------------------------------------------------------
        // Serialize the list of configurations to an XML file.
        // --------------------------------------------------------------------
        var serializer = new XmlSerializer(typeof(List<BarcodeConfig>));
        using (var writeStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
        {
            serializer.Serialize(writeStream, configsToSave);
        }

        // --------------------------------------------------------------------
        // Deserialize the configurations back from the XML file.
        // --------------------------------------------------------------------
        List<BarcodeConfig> loadedConfigs;
        using (var readStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
        {
            loadedConfigs = (List<BarcodeConfig>)serializer.Deserialize(readStream);
        }

        // --------------------------------------------------------------------
        // Process each configuration sequentially and generate the barcode image.
        // --------------------------------------------------------------------
        int index = 1;
        foreach (var cfg in loadedConfigs)
        {
            // Resolve the symbology name to the corresponding BaseEncodeType enum value using reflection.
            var field = typeof(EncodeTypes).GetField(cfg.SymbologyName);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {cfg.SymbologyName}");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

            // Build an output file path for the generated barcode image.
            string outputPath = Path.Combine(Path.GetTempPath(), $"barcode_{index}_{cfg.SymbologyName}.png");

            // Generate and save the barcode image.
            using (var generator = new BarcodeGenerator(encodeType, cfg.CodeText))
            {
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated {cfg.SymbologyName} barcode at: {outputPath}");
            index++;
        }
    }
}