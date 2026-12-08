// Title: Hide barcode text in batch-generated QR code images
// Description: Demonstrates how to generate multiple QR code images while suppressing the visible barcode text.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to control QR code appearance. Typical scenarios include creating QR codes for UI elements or printed media where the human‑readable text is unnecessary. Developers often need to hide or reposition the code text to meet design requirements.
// Prompt: Hide main barcode text for a batch of QR code images by setting CodetextParameters.Visible to false.
// Tags: qr, hide-text, barcode-generation, png, barcodegenerator, codetextparameters, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a batch of QR code images with the main barcode text hidden.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates QR codes,
    /// hides their text, saves them as PNG files, and lists the generated file paths.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "QRBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Collect paths of generated files for later display
        List<string> generatedFiles = new List<string>();
        int batchSize = 5; // safe small batch

        // Generate QR codes in a loop
        for (int i = 1; i <= batchSize; i++)
        {
            // Define the code text for this QR code
            string codeText = $"Sample{i}";
            // Determine the output file path
            string filePath = Path.Combine(batchFolder, $"qr_{i}.png");

            // Initialize the barcode generator with QR symbology and the specified text
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
            {
                // Hide the main barcode text by setting its location to None
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Save the QR code image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Store the generated file path
            generatedFiles.Add(filePath);
        }

        // Output the list of generated QR code images
        Console.WriteLine("Generated QR code images with hidden text:");
        foreach (var file in generatedFiles)
        {
            Console.WriteLine(file);
        }
    }
}