// Title: Load checksum settings from JSON configuration and generate barcodes
// Description: Demonstrates reading a JSON file that maps barcode symbologies to checksum settings, applying those settings, and generating PNG images using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode configuration and generation category, illustrating how to use EncodeTypes, BarcodeGenerator, and related parameter classes to customize barcode creation. Developers often need to externalize barcode options such as checksum enablement, read them at runtime, and produce images for various symbologies.
// Prompt: Create a configuration file storing default checksum settings per symbology and load it during barcode initialization.
// Tags: barcode, checksum, configuration, json, aspose.barcode, generation, png, encode-types

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates loading checksum settings from a JSON configuration file
/// and generating barcode images for each configured symbology using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Creates a temporary configuration file,
    /// reads checksum settings, and generates PNG barcodes accordingly.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare in‑memory configuration data: symbology name → checksum setting
        // --------------------------------------------------------------------
        var configData = new Dictionary<string, string>
        {
            { "Code39Extended", "Yes" },
            { "Code93Extended", "No" },
            { "Code128", "Yes" }
        };

        // --------------------------------------------------------------------
        // 2. Create a temporary folder to store the config file and generated images
        // --------------------------------------------------------------------
        string tempRoot = Path.Combine(Path.GetTempPath(), "BarcodeConfigDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);
        string configPath = Path.Combine(tempRoot, "checksumConfig.json");

        // --------------------------------------------------------------------
        // 3. Serialize configuration to JSON and write it to disk
        // --------------------------------------------------------------------
        string json = JsonSerializer.Serialize(configData, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(configPath, json);
        Console.WriteLine($"Configuration saved to: {configPath}");

        // --------------------------------------------------------------------
        // 4. Load configuration from the JSON file
        // --------------------------------------------------------------------
        if (!File.Exists(configPath))
        {
            Console.WriteLine("Configuration file not found.");
            return;
        }

        string loadedJson = File.ReadAllText(configPath);
        var loadedConfig = JsonSerializer.Deserialize<Dictionary<string, string>>(loadedJson);
        if (loadedConfig == null)
        {
            Console.WriteLine("Failed to deserialize configuration.");
            return;
        }

        // --------------------------------------------------------------------
        // 5. Iterate over each configured symbology and generate the barcode
        // --------------------------------------------------------------------
        foreach (var kvp in loadedConfig)
        {
            string symName = kvp.Key;
            string checksumSetting = kvp.Value;

            // Resolve the symbology name to a BaseEncodeType enum value via reflection
            FieldInfo field = typeof(EncodeTypes).GetField(symName, BindingFlags.Public | BindingFlags.Static);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {symName}");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            string sampleText = "Sample123";

            // Create a BarcodeGenerator instance and apply the checksum setting
            using (var generator = new BarcodeGenerator(encodeType, sampleText))
            {
                // Convert the string setting to the EnableChecksum enum
                if (!Enum.TryParse<EnableChecksum>(checksumSetting, out EnableChecksum enableChecksum))
                {
                    Console.WriteLine($"Invalid checksum setting '{checksumSetting}' for {symName}. Using default.");
                    enableChecksum = EnableChecksum.Default;
                }

                generator.Parameters.Barcode.IsChecksumEnabled = enableChecksum;

                // Save the generated barcode as a PNG image
                string imagePath = Path.Combine(tempRoot, $"{symName}.png");
                try
                {
                    generator.Save(imagePath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated {symName} barcode with checksum '{enableChecksum}' at: {imagePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error generating barcode for {symName}: {ex.Message}");
                }
            }
        }

        Console.WriteLine("Demo completed.");
    }
}