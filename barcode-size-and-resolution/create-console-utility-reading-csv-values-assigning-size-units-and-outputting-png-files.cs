// Title: CSV‑Driven Barcode Generation to PNG Files
// Description: Demonstrates reading barcode data from a CSV file, assigning X‑dimension units, and saving each barcode as a PNG image using Aspose.BarCode.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator, EncodeTypes, and XDimension properties for batch barcode creation. Typical use cases include generating product labels, QR codes, or data‑matrix images from external data sources such as CSV or database tables. Developers often need to map size units, set resolution, and export to common image formats.
// Prompt: Create console utility reading CSV values, assigning size units, and outputting PNG files.
// Tags: barcode, generation, csv, png, aspose.barcode, xdimension, resolution

using System;
using System.IO;
using System.Globalization;
using System.Reflection;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Console utility that reads barcode specifications from a CSV file,
/// configures size units, and generates PNG images using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary CSV, processes each row,
    /// generates corresponding barcodes, and saves them as PNG files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare a temporary CSV file with sample data for demonstration.
        // --------------------------------------------------------------------
        string tempCsvPath = Path.Combine(Path.GetTempPath(), "sample_" + Guid.NewGuid().ToString("N") + ".csv");
        var csvLines = new List<string>
        {
            "CodeText,EncodeType,Dimension,Unit",
            "12345678,Code128,2,Millimeters",
            "ABCD,QR,3,Pixels",
            "ASPOSE,DataMatrix,1.5,Millimeters"
        };
        File.WriteAllLines(tempCsvPath, csvLines);

        // --------------------------------------------------------------------
        // 2. Create an output directory for the generated PNG files.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        Console.WriteLine($"Reading CSV from: {tempCsvPath}");
        Console.WriteLine($"Saving barcodes to: {outputDir}");

        // --------------------------------------------------------------------
        // 3. Read all lines from the CSV file.
        // --------------------------------------------------------------------
        string[] lines = File.ReadAllLines(tempCsvPath);
        if (lines.Length <= 1)
        {
            Console.WriteLine("CSV file does not contain data rows.");
            return;
        }

        // --------------------------------------------------------------------
        // 4. Process each data row (skip header).
        // --------------------------------------------------------------------
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue; // Skip empty lines

            string[] parts = line.Split(',');
            if (parts.Length < 4)
            {
                Console.WriteLine($"Skipping malformed line {i + 1}: {line}");
                continue;
            }

            // Extract and trim individual fields.
            string codeText = parts[0].Trim();
            string encodeTypeName = parts[1].Trim();
            string dimensionStr = parts[2].Trim();
            string unitStr = parts[3].Trim();

            // Parse the dimension value using invariant culture.
            if (!float.TryParse(dimensionStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float dimension))
            {
                Console.WriteLine($"Invalid dimension on line {i + 1}: {dimensionStr}");
                continue;
            }

            // Resolve the EncodeType enum value from its name.
            BaseEncodeType encodeType = ResolveEncodeType(encodeTypeName);
            if (encodeType == null)
            {
                Console.WriteLine($"Unknown encode type on line {i + 1}: {encodeTypeName}");
                continue;
            }

            // Build the output file path.
            string outputPath = Path.Combine(outputDir, $"{codeText}_{encodeTypeName}.png");

            try
            {
                // ------------------------------------------------------------
                // 5. Generate the barcode with the specified parameters.
                // ------------------------------------------------------------
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    // Assign XDimension based on the unit specified in the CSV.
                    if (unitStr.Equals("Pixels", StringComparison.OrdinalIgnoreCase))
                    {
                        generator.Parameters.Barcode.XDimension.Pixels = dimension;
                    }
                    else if (unitStr.Equals("Millimeters", StringComparison.OrdinalIgnoreCase))
                    {
                        generator.Parameters.Barcode.XDimension.Millimeters = dimension;
                    }
                    else
                    {
                        Console.WriteLine($"Unsupported unit on line {i + 1}: {unitStr}. Using default.");
                    }

                    // Optional: set resolution for better image quality.
                    generator.Parameters.Resolution = 300f;

                    // Save the generated barcode as a PNG file.
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated barcode: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating barcode for line {i + 1}: {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 6. Clean up the temporary CSV file.
        // --------------------------------------------------------------------
        try
        {
            File.Delete(tempCsvPath);
        }
        catch
        {
            // Ignore any deletion errors.
        }

        Console.WriteLine("Processing completed.");
    }

    /// <summary>
    /// Resolves a string representation of a symbology name to its corresponding <see cref="BaseEncodeType"/> value.
    /// </summary>
    /// <param name="symbologyName">The name of the barcode symbology (e.g., "Code128", "QR").</param>
    /// <returns>The matching <see cref="BaseEncodeType"/> instance, or <c>null</c> if not found.</returns>
    static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        if (string.IsNullOrWhiteSpace(symbologyName))
            return null;

        // Try exact field name first.
        var field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
        {
            // Fallback to case‑insensitive match.
            field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        }

        if (field == null)
            return null;

        return field.GetValue(null) as BaseEncodeType;
    }
}