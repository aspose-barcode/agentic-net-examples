// Title: Benchmark ExportToXml and ImportFromXml for large barcode datasets
// Description: Demonstrates measuring performance of Aspose.BarCode's XML export and import for multiple barcode symbologies.
// Category-Description: This example belongs to the Aspose.BarCode performance testing category, showcasing how to use BarcodeGenerator, ExportToXml, and ImportFromXml APIs. Developers often need to benchmark serialization speed when handling large barcode collections for storage or transmission. The snippet illustrates typical use cases such as bulk barcode generation, XML serialization, and deserialization, helping optimize throughput in high‑volume scenarios.
// Prompt: Create a performance benchmark that measures time taken to ExportToXml and ImportFromXml for large barcode datasets.
// Tags: barcode, performance, benchmark, xml, exporttoxml, importfromxml, aspose.barcode, encode-types

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a simple performance benchmark for exporting and importing barcode definitions to and from XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the benchmark application.
    /// Generates a set of barcode generators, measures ExportToXml and ImportFromXml timings, and outputs the results.
    /// </summary>
    static void Main()
    {
        // Define a list of symbology names that correspond to EncodeTypes members.
        var symbologies = new List<string>
        {
            "Code128",
            "QR",
            "Pdf417",
            "DataMatrix",
            "Aztec"
        };

        // Create a BarcodeGenerator for each symbology.
        var generators = new List<BarcodeGenerator>();
        foreach (var name in symbologies)
        {
            // Use reflection to obtain the EncodeTypes field matching the symbology name.
            var field = typeof(EncodeTypes).GetField(name, BindingFlags.Public | BindingFlags.Static);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {name}");
                continue;
            }

            // Cast the field value to BaseEncodeType and instantiate the generator with sample text.
            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            var generator = new BarcodeGenerator(encodeType, $"Sample_{name}");

            // Adjust a parameter to ensure some variation in the generated barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            generators.Add(generator);
        }

        // Lists to store timing results and the generated XML streams.
        var exportTimes = new List<long>();
        var importTimes = new List<long>();
        var xmlStreams = new List<MemoryStream>();

        // -------------------- Export to XML benchmark --------------------
        foreach (var gen in generators)
        {
            var ms = new MemoryStream();
            var sw = Stopwatch.StartNew();

            // Serialize the barcode definition to XML.
            gen.ExportToXml(ms);

            sw.Stop();
            exportTimes.Add(sw.ElapsedMilliseconds);
            ms.Position = 0; // Reset stream position for later import.
            xmlStreams.Add(ms);
        }

        // -------------------- Import from XML benchmark --------------------
        foreach (var ms in xmlStreams)
        {
            var sw = Stopwatch.StartNew();

            // Deserialize the barcode definition from XML.
            using (var importedGen = BarcodeGenerator.ImportFromXml(ms))
            {
                // No further processing required; timing only.
            }

            sw.Stop();
            importTimes.Add(sw.ElapsedMilliseconds);
            ms.Position = 0; // Reset for potential reuse.
        }

        // -------------------- Output results --------------------
        Console.WriteLine("ExportToXml timings (ms):");
        for (int i = 0; i < exportTimes.Count; i++)
        {
            Console.WriteLine($"{symbologies[i]}: {exportTimes[i]}");
        }

        Console.WriteLine("ImportFromXml timings (ms):");
        for (int i = 0; i < importTimes.Count; i++)
        {
            Console.WriteLine($"{symbologies[i]}: {importTimes[i]}");
        }

        // -------------------- Cleanup resources --------------------
        foreach (var gen in generators)
        {
            gen.Dispose();
        }

        foreach (var ms in xmlStreams)
        {
            ms.Dispose();
        }
    }
}