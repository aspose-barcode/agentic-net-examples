// Title: Batch Barcode Generator from JSON Configuration
// Description: Demonstrates reading a JSON file that defines multiple barcode specifications and generating each barcode image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to programmatically create various barcode symbologies in bulk. It uses the BarcodeGenerator class together with EncodeTypes to configure symbology, resolution, and anti‑aliasing. Typical use cases include automated label creation, inventory systems, and mass‑production of QR codes or product barcodes. Developers often need to parse external configuration (e.g., JSON) and output images in common formats such as PNG.
// Prompt: Develop a console utility that reads a JSON configuration file to produce multiple barcode types in batch.
// Tags: barcode, batch, json, aspose.barcode, console, generation, png, encode types

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace BarcodeBatchGenerator
{
    /// <summary>
    /// Represents a single barcode generation instruction read from the JSON configuration.
    /// </summary>
    public class ConfigItem
    {
        public string Type { get; set; }
        public string CodeText { get; set; }
        public string OutputPath { get; set; }
    }

    /// <summary>
    /// Entry point for the batch barcode generation console utility.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Reads a JSON configuration file (or the default "barcodeConfig.json") and generates each specified barcode.
        /// </summary>
        /// <param name="args">Optional command‑line argument specifying the path to the configuration file.</param>
        static void Main(string[] args)
        {
            // Determine configuration file path: use first argument if supplied, otherwise default.
            string configPath = args.Length > 0 ? args[0] : "barcodeConfig.json";

            // Verify that the configuration file exists before proceeding.
            if (!File.Exists(configPath))
            {
                Console.WriteLine($"Configuration file not found: {configPath}");
                return;
            }

            List<ConfigItem> items;
            try
            {
                // Read the entire JSON file content.
                string json = File.ReadAllText(configPath);
                // Deserialize JSON into a list of ConfigItem objects.
                items = JsonSerializer.Deserialize<List<ConfigItem>>(json);
                if (items == null)
                {
                    Console.WriteLine("Configuration file is empty or invalid.");
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read configuration: {ex.Message}");
                return;
            }

            // Process each configuration entry.
            foreach (var item in items)
            {
                // Validate required fields.
                if (string.IsNullOrWhiteSpace(item.Type) ||
                    string.IsNullOrWhiteSpace(item.CodeText) ||
                    string.IsNullOrWhiteSpace(item.OutputPath))
                {
                    Console.WriteLine("Skipping entry with missing fields.");
                    continue;
                }

                // Resolve the EncodeTypes enum value from the string name.
                var field = typeof(EncodeTypes).GetField(item.Type);
                if (field == null)
                {
                    Console.WriteLine($"Unknown symbology: {item.Type}");
                    continue;
                }

                BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

                try
                {
                    // Create a barcode generator for the specified type and text.
                    using (var generator = new BarcodeGenerator(encodeType, item.CodeText))
                    {
                        // Optional: set high resolution and enable anti‑aliasing for better image quality.
                        generator.Parameters.Resolution = 300f;
                        generator.Parameters.UseAntiAlias = true;

                        // Ensure the output directory exists.
                        string dir = Path.GetDirectoryName(item.OutputPath);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        // Save the generated barcode as a PNG file.
                        generator.Save(item.OutputPath, BarCodeImageFormat.Png);
                        Console.WriteLine($"Generated {item.Type} barcode to {item.OutputPath}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to generate barcode for type {item.Type}: {ex.Message}");
                }
            }
        }
    }
}