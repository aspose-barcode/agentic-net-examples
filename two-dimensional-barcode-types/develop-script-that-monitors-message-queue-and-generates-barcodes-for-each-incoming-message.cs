// Title: Generate Barcodes from Simulated Message Queue
// Description: This example creates a Code128 barcode for each message in a simulated queue and saves the images as PNG files.
// Category-Description: Shows how to use Aspose.BarCode.Generation to produce barcodes in .NET applications. Typical scenarios include encoding order IDs, tracking numbers, or any textual data for printing or digital distribution. Developers often work with BarcodeGenerator, EncodeTypes, and image format classes to customize size, colors, and fonts.
// Prompt: Develop a script that monitors a message queue and generates barcodes for each incoming message.
// Tags: barcode symbology, generation, png, code128, aspose.barcode, message-queue

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation for messages, simulating a message‑queue workflow.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Simulates a message queue, generates barcodes, and saves them to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Simulated message queue: list of messages to be encoded as barcodes
        List<string> messages = new List<string>
        {
            "Hello123",
            "Order001",
            "SampleMessage"
        };

        // Create a unique temporary output directory for the generated barcode images
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        Console.WriteLine($"Saving barcodes to: {outputDir}");

        // Generate a barcode for each message in the simulated queue
        foreach (var msg in messages)
        {
            GenerateBarcode(msg, outputDir);
        }

        // Real implementation would subscribe to a message queue (e.g., Azure Service Bus, RabbitMQ)
        // and call GenerateBarcode for each received message.
    }

    /// <summary>
    /// Generates a Code128 barcode image for the specified text and saves it to the given directory.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="outputDir">The directory where the barcode image will be saved.</param>
    static void GenerateBarcode(string codeText, string outputDir)
    {
        // Choose Code128 symbology for encoding
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Build the full file path for the PNG image
        string filePath = Path.Combine(outputDir, $"{codeText}_{encodeType.TypeName}.png");

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set visual parameters: dimensions, font, colors, etc.
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.BarHeight.Point = 30f;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated barcode as a PNG file
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Generated barcode for '{codeText}' at {filePath}");
    }
}