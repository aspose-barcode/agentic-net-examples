// Title: Load Aspose.BarCode ProcessorSettings from JSON configuration
// Description: Demonstrates reading processor configuration values from a JSON file and applying them to Aspose.BarCode's global ProcessorSettings.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating how to use the BarCodeReader class together with its ProcessorSettings static properties. Typical use cases include tuning multithreading behavior for barcode recognition workloads. Developers often need to load such settings from external files (e.g., JSON) at application startup to enable flexible deployment.
// Prompt: Write a configuration loader that reads ProcessorSettings values from a JSON file at application startup.
// Tags: configuration, json, processorsettings, barcode, aspose.barcode, barcodereader

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Represents the JSON-serializable configuration for Aspose.BarCode processor settings.
/// </summary>
class ProcessorConfig
{
    public bool UseAllCores { get; set; }
    public int UseOnlyThisCoresCount { get; set; }
    public int MaxAdditionalAllowedThreads { get; set; }
}

/// <summary>
/// Entry point of the application that loads processor settings from a JSON file
/// and demonstrates that the settings are applied to the BarCodeReader.
/// </summary>
class Program
{
    /// <summary>
    /// Application startup method. Loads configuration, applies it to
    /// BarCodeReader.ProcessorSettings, and creates a sample BarCodeReader instance.
    /// </summary>
    static void Main()
    {
        // Path to the JSON configuration file.
        const string configPath = "processorSettings.json";

        ProcessorConfig config = null;

        // Check if the configuration file exists.
        if (File.Exists(configPath))
        {
            // Open the file for reading and deserialize the JSON into a ProcessorConfig object.
            using (FileStream fs = File.OpenRead(configPath))
            {
                config = JsonSerializer.Deserialize<ProcessorConfig>(fs);
            }

            if (config != null)
            {
                // Apply the deserialized settings to the global ProcessorSettings.
                BarCodeReader.ProcessorSettings.UseAllCores = config.UseAllCores;
                BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = config.UseOnlyThisCoresCount;
                BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = config.MaxAdditionalAllowedThreads;

                Console.WriteLine("ProcessorSettings loaded from JSON:");
                Console.WriteLine($"UseAllCores = {BarCodeReader.ProcessorSettings.UseAllCores}");
                Console.WriteLine($"UseOnlyThisCoresCount = {BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount}");
                Console.WriteLine($"MaxAdditionalAllowedThreads = {BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads}");
            }
            else
            {
                Console.WriteLine("Failed to deserialize configuration. Using default ProcessorSettings.");
            }
        }
        else
        {
            Console.WriteLine($"Configuration file '{configPath}' not found. Using default ProcessorSettings.");
        }

        // Example usage: create a BarCodeReader instance (no actual image needed for this demo).
        // This demonstrates that the settings are applied to the reader.
        using (var reader = new BarCodeReader())
        {
            Console.WriteLine("Reader initialized. Current ProcessorSettings:");
            Console.WriteLine($"UseAllCores = {BarCodeReader.ProcessorSettings.UseAllCores}");
            Console.WriteLine($"UseOnlyThisCoresCount = {BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount}");
            Console.WriteLine($"MaxAdditionalAllowedThreads = {BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads}");
        }
    }
}