// Title: Generate Barcodes from JSON Size Parameters
// Description: Demonstrates reading barcode size settings from a JSON file, configuring Aspose.BarCode's BarcodeGenerator, and saving PNG images to a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to deserialize configuration data, map symbology names to EncodeTypes via reflection, and apply size‑related parameters (XDimension, BarHeight) before exporting barcodes. Developers frequently need to batch‑create barcodes with varying dimensions, making this pattern useful for automation scripts, reporting tools, and inventory systems.
// Prompt: Read barcode size parameters from JSON, apply to BarcodeGenerator, and output PNG images to a folder.
// Tags: barcode, json, size, png, aspose.barcode, generation, encode-types

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace BarcodeSizeFromJson
{
    /// <summary>
    /// Holds the parameters for a single barcode definition that are read from the JSON file.
    /// </summary>
    public class BarcodeParams
    {
        public string Symbology { get; set; }
        public string CodeText { get; set; }
        public float? XDimension { get; set; }
        public float? BarHeight { get; set; }
    }

    /// <summary>
    /// Entry point for the barcode generation example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Reads barcode definitions from a JSON file, applies size parameters, and saves PNG images.
        /// </summary>
        static void Main()
        {
            // Determine the path of the JSON file located in the current working directory.
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_params.json");

            // If the JSON file does not exist, create a sample file with a few definitions.
            if (!File.Exists(jsonPath))
            {
                var sample = new List<BarcodeParams>
                {
                    new BarcodeParams { Symbology = "QR", CodeText = "SampleQR1", XDimension = 4f },
                    new BarcodeParams { Symbology = "Code128", CodeText = "12345678", BarHeight = 30f },
                    new BarcodeParams { Symbology = "MicroQR", CodeText = "MQR", XDimension = 3f }
                };
                var json = JsonSerializer.Serialize(sample, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Sample JSON created at: {jsonPath}");
            }

            // Read the JSON content and deserialize it into a list of BarcodeParams objects.
            List<BarcodeParams> items;
            try
            {
                string jsonContent = File.ReadAllText(jsonPath);
                items = JsonSerializer.Deserialize<List<BarcodeParams>>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (items == null)
                {
                    Console.WriteLine("No barcode definitions found in JSON.");
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read or parse JSON: {ex.Message}");
                return;
            }

            // Create a unique temporary folder where the generated PNG files will be stored.
            string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(outputFolder);
            Console.WriteLine($"Barcodes will be saved to: {outputFolder}");

            int index = 0;
            // Process each barcode definition.
            foreach (var param in items)
            {
                index++;

                // Validate required fields.
                if (string.IsNullOrWhiteSpace(param.Symbology) || string.IsNullOrWhiteSpace(param.CodeText))
                {
                    Console.WriteLine($"Item {index}: Missing Symbology or CodeText, skipping.");
                    continue;
                }

                // Resolve the symbology name to the corresponding EncodeTypes enum value using reflection.
                FieldInfo field = typeof(EncodeTypes).GetField(param.Symbology);
                if (field == null)
                {
                    Console.WriteLine($"Item {index}: Unknown symbology '{param.Symbology}', skipping.");
                    continue;
                }
                BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

                // Initialize the barcode generator with the resolved symbology and the provided code text.
                using (var generator = new BarcodeGenerator(encodeType, param.CodeText))
                {
                    // Apply XDimension if it is specified in the JSON.
                    if (param.XDimension.HasValue)
                    {
                        generator.Parameters.Barcode.XDimension.Point = param.XDimension.Value;
                    }

                    // Apply BarHeight if it is specified and greater than zero.
                    if (param.BarHeight.HasValue && param.BarHeight.Value > 0f)
                    {
                        generator.Parameters.Barcode.BarHeight.Point = param.BarHeight.Value;
                    }

                    // Build a safe file name and save the barcode as a PNG image.
                    string safeSym = param.Symbology.Replace("/", "_");
                    string fileName = $"{safeSym}_{index}.png";
                    string filePath = Path.Combine(outputFolder, fileName);

                    try
                    {
                        generator.Save(filePath, BarCodeImageFormat.Png);
                        Console.WriteLine($"Generated: {filePath}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Item {index}: Failed to generate barcode - {ex.Message}");
                    }
                }
            }

            Console.WriteLine("Processing completed.");
        }
    }
}