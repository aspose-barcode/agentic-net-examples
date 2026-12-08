// Title: Generate barcode from JSON configuration file
// Description: Demonstrates reading barcode appearance settings from a JSON file and generating a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as AutoSizeMode, XDimension, and padding via a configuration file. It uses BarcodeGenerator, EncodeTypes, and related parameter classes, a common task for developers needing dynamic barcode creation based on external settings.
// Prompt: Design a configuration file format to store barcode appearance settings such as AutoSizeMode, XDimension, and padding values.
// Tags: barcode, configuration, json, autosizemode, xdimension, padding, aspose.barcode, generation, png

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Represents barcode generation settings that can be persisted in a JSON configuration file.
/// </summary>
class BarcodeConfig
{
    public string AutoSizeMode { get; set; } = "None";
    public float XDimension { get; set; } = 2f;
    public float PaddingLeft { get; set; } = 5f;
    public float PaddingTop { get; set; } = 5f;
    public float PaddingRight { get; set; } = 5f;
    public float PaddingBottom { get; set; } = 5f;
    public string CodeText { get; set; } = "ASPOSE";
    public string Symbology { get; set; } = "Code128";
    public string OutputPath { get; set; } = "barcode.png";
}

/// <summary>
/// Entry point of the example. Reads configuration, creates a barcode, and saves it as an image.
/// </summary>
class Program
{
    static void Main()
    {
        const string configFile = "barcodeConfig.json";

        BarcodeConfig config;

        // Load existing configuration or create a default one
        if (File.Exists(configFile))
        {
            try
            {
                string json = File.ReadAllText(configFile);
                config = JsonSerializer.Deserialize<BarcodeConfig>(json);
                if (config == null)
                {
                    Console.WriteLine("Failed to deserialize config. Using defaults.");
                    config = new BarcodeConfig();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading config: {ex.Message}");
                config = new BarcodeConfig();
            }
        }
        else
        {
            config = new BarcodeConfig();
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(configFile, json);
                Console.WriteLine($"Default config created at '{configFile}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing default config: {ex.Message}");
            }
        }

        // Resolve symbology name to BaseEncodeType via reflection
        var field = typeof(EncodeTypes).GetField(config.Symbology);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology '{config.Symbology}'. Using Code128.");
            field = typeof(EncodeTypes).GetField("Code128");
        }
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Initialize the barcode generator with the resolved symbology and code text
        using (var generator = new BarcodeGenerator(encodeType, config.CodeText))
        {
            // Apply AutoSizeMode if valid; otherwise fallback to None
            if (Enum.TryParse<AutoSizeMode>(config.AutoSizeMode, true, out var autoMode))
            {
                generator.Parameters.AutoSizeMode = autoMode;
            }
            else
            {
                Console.WriteLine($"Invalid AutoSizeMode '{config.AutoSizeMode}'. Using None.");
                generator.Parameters.AutoSizeMode = AutoSizeMode.None;
            }

            // Set XDimension (module width) in points
            generator.Parameters.Barcode.XDimension.Point = config.XDimension;

            // Configure padding values in points
            generator.Parameters.Barcode.Padding.Left.Point = config.PaddingLeft;
            generator.Parameters.Barcode.Padding.Top.Point = config.PaddingTop;
            generator.Parameters.Barcode.Padding.Right.Point = config.PaddingRight;
            generator.Parameters.Barcode.Padding.Bottom.Point = config.PaddingBottom;

            // Generate and save the barcode image
            try
            {
                generator.Save(config.OutputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to '{config.OutputPath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating barcode: {ex.Message}");
            }
        }
    }
}