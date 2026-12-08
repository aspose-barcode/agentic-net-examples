// Title: Batch QR Code Generation from CSV with Custom Font Sizes
// Description: Demonstrates reading a CSV file containing text and font size values, generating a QR code for each row, and saving the images as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.QR, configure QR error correction, and apply manual font sizing via CodeTextParameters. Typical use cases include bulk creation of QR codes for marketing, inventory, or authentication purposes where each code requires distinct display text styling. Developers often need to automate barcode creation from data sources such as CSV, Excel, or databases, and customize visual attributes like font size, color, and error correction level.
/// Prompt: Batch generate QR codes with custom texts from a CSV file, applying unique font sizes per row.
/// Tags: qr, barcode, generation, csv, custom font size, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides a console application that reads a CSV file containing text and font size values,
/// generates QR codes for each entry, and saves them as PNG images in a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the batch QR code generation process.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the batch operation
        string outputFolder = Path.Combine(Path.GetTempPath(), "QrBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Prepare a sample CSV file with text and font size per row
        string csvPath = Path.Combine(outputFolder, "data.csv");
        var sampleLines = new List<string>
        {
            "Hello World,12",
            "Aspose.BarCode,14",
            "QR Code Sample,16",
            "Custom Font Size,18",
            "Final Row,20"
        };
        File.WriteAllLines(csvPath, sampleLines);

        // Verify that the CSV file exists before processing
        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"CSV file not found: {csvPath}");
            return;
        }

        // Read all rows from the CSV file
        string[] rows = File.ReadAllLines(csvPath);
        for (int i = 0; i < rows.Length; i++)
        {
            string line = rows[i];
            if (string.IsNullOrWhiteSpace(line))
                continue; // Skip empty lines

            // Split the line into text and font size components
            string[] parts = line.Split(',');
            if (parts.Length < 2)
            {
                Console.WriteLine($"Invalid CSV format at line {i + 1}: {line}");
                continue;
            }

            string text = parts[0].Trim();

            // Parse the font size; if invalid, report and skip the row
            if (!float.TryParse(parts[1].Trim(), out float fontSize))
            {
                Console.WriteLine($"Invalid font size at line {i + 1}: {parts[1]}");
                continue;
            }

            // Determine the output file name and path for the generated QR code
            string fileName = $"qr_{i + 1}.png";
            string filePath = Path.Combine(outputFolder, fileName);

            try
            {
                // Initialize the barcode generator for QR encoding with the specified text
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, text))
                {
                    // Set QR-specific error correction level (optional)
                    generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                    // Apply manual font sizing for the code text displayed under the QR image
                    generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                    generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = fontSize;

                    // Save the generated QR code as a PNG image
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated QR code: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate QR for line {i + 1}: {ex.Message}");
            }
        }

        Console.WriteLine($"All QR codes saved to: {outputFolder}");
    }
}