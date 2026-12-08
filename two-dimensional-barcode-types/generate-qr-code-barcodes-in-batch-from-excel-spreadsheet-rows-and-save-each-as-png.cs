// Title: Batch QR Code Generation from Excel to PNG
// Description: Demonstrates reading rows from an Excel worksheet, generating a QR Code for each cell value, and saving the images as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to combine Aspose.Cells for data extraction with Aspose.BarCode to create QR Code barcodes. It covers typical batch‑processing scenarios where each spreadsheet row represents a distinct barcode payload, a common requirement for inventory, ticketing, or marketing applications. Developers often need to automate barcode creation, configure size and error correction, and output images in standard formats such as PNG.
// Prompt: Generate QR Code barcodes in batch from Excel spreadsheet rows and save each as PNG.
// Tags: qr code, batch generation, excel, png, aspose.barcode, aspose.cells, barcode generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Cells;
using Aspose.Cells.Drawing;
using Aspose.Drawing;

/// <summary>
/// Reads an Excel file, generates a QR Code for each non‑empty cell in the first column,
/// and saves the resulting PNG images to an output folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Handles command‑line arguments, prepares sample data if needed,
    /// performs the batch QR Code generation, and reports the results.
    /// </summary>
    /// <param name="args">
    /// args[0] – optional path to the source Excel file.<br/>
    /// args[1] – optional path to the output folder for generated PNG images.
    /// </param>
    static void Main(string[] args)
    {
        // ------------------------------------------------------------
        // Determine Excel file path and output folder (use temp paths if not supplied)
        // ------------------------------------------------------------
        string excelPath = args.Length > 0
            ? args[0]
            : Path.Combine(Path.GetTempPath(), "BatchQR_" + Guid.NewGuid().ToString("N") + ".xlsx");

        string outputFolder = args.Length > 1
            ? args[1]
            : Path.Combine(Path.GetTempPath(), "BatchQR_Output_" + Guid.NewGuid().ToString("N"));

        // ------------------------------------------------------------
        // Ensure the output folder exists
        // ------------------------------------------------------------
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // ------------------------------------------------------------
        // If the Excel file does not exist, create a sample workbook with a few rows
        // ------------------------------------------------------------
        if (!File.Exists(excelPath))
        {
            using (var sampleWorkbook = new Workbook())
            {
                Worksheet sheet = sampleWorkbook.Worksheets[0];
                for (int i = 0; i < 5; i++)
                {
                    string sampleText = $"Sample QR Text {i + 1}";
                    sheet.Cells[i, 0].PutValue(sampleText);
                }
                sampleWorkbook.Save(excelPath);
            }
        }

        // ------------------------------------------------------------
        // Validate the Excel file exists before processing
        // ------------------------------------------------------------
        if (!File.Exists(excelPath))
        {
            Console.WriteLine($"Excel file not found: {excelPath}");
            return;
        }

        // List to keep track of generated image files
        List<string> generatedFiles = new List<string>();

        // ------------------------------------------------------------
        // Load the workbook and process each row in the first worksheet
        // ------------------------------------------------------------
        using (var workbook = new Workbook(excelPath))
        {
            Worksheet worksheet = workbook.Worksheets[0];
            int maxRow = worksheet.Cells.MaxDataRow;

            for (int row = 0; row <= maxRow; row++)
            {
                // Read the cell value, trim whitespace, and skip empty rows
                string codeText = worksheet.Cells[row, 0].StringValue?.Trim();
                if (string.IsNullOrEmpty(codeText))
                {
                    continue;
                }

                // Build the output file path for the current QR code
                string outputPath = Path.Combine(outputFolder, $"QR_Row{row + 1}.png");

                try
                {
                    // ------------------------------------------------------------
                    // Generate QR Code using Aspose.BarCode
                    // ------------------------------------------------------------
                    using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
                    {
                        // Configure module size, error correction level, and image resolution
                        generator.Parameters.Barcode.XDimension.Pixels = 4f;
                        generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
                        generator.Parameters.Resolution = 300f;

                        // Save the barcode as a PNG image
                        generator.Save(outputPath, BarCodeImageFormat.Png);
                    }

                    // Record successful generation and inform the user
                    generatedFiles.Add(outputPath);
                    Console.WriteLine($"Generated QR code for row {row + 1}: {outputPath}");
                }
                catch (BarCodeException ex)
                {
                    // Report any generation errors but continue processing remaining rows
                    Console.WriteLine($"Failed to generate QR code for row {row + 1}: {ex.Message}");
                }
            }
        }

        // ------------------------------------------------------------
        // Summary of batch operation
        // ------------------------------------------------------------
        Console.WriteLine($"Batch generation completed. Total barcodes created: {generatedFiles.Count}");
    }
}