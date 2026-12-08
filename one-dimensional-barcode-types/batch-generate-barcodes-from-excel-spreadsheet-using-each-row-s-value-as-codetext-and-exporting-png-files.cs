// Title: Batch generate Code128 barcodes from Excel rows to PNG files
// Description: Demonstrates reading an Excel spreadsheet, using each cell value as barcode text, and exporting PNG images with Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to combine Aspose.Cells for data extraction with Aspose.BarCode for image creation. It covers typical batch‑processing scenarios where developers need to turn tabular data into barcodes, using classes like Workbook, Worksheet, BarcodeGenerator, and BarCodeImageFormat. Ideal for automating label creation, inventory tagging, or any workflow that requires bulk barcode output.
// Prompt: Batch generate barcodes from an Excel spreadsheet, using each row’s value as CodeText and exporting PNG files.
// Tags: code128, barcode generation, excel, png, aspose.barcode, aspose.cells, batch, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Cells;
using Aspose.Cells.Drawing;

/// <summary>
/// Example program that reads an Excel file, generates a Code128 barcode for each non‑empty cell in the first column,
/// and saves the barcodes as PNG images in a temporary folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates sample data, processes the Excel file, and writes PNG barcode files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output PNG files.
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Generate a temporary Excel workbook containing sample barcode texts.
        string excelPath = Path.Combine(Path.GetTempPath(), "SampleData_" + Guid.NewGuid().ToString("N") + ".xlsx");
        CreateSampleExcel(excelPath);

        // Load the workbook and select the first worksheet.
        var workbook = new Workbook(excelPath);
        var worksheet = workbook.Worksheets[0];

        // Determine the last row that contains data.
        int maxRow = worksheet.Cells.MaxDataRow;

        // Iterate through each row in the first column.
        for (int row = 0; row <= maxRow; row++)
        {
            var cell = worksheet.Cells[row, 0];
            string codeText = cell.StringValue?.Trim();

            // Skip empty cells.
            if (string.IsNullOrEmpty(codeText))
                continue;

            // Build the output file name and path.
            string fileName = $"Barcode_{row + 1}.png";
            string filePath = Path.Combine(outputFolder, fileName);

            // Generate a Code128 barcode for the cell value.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Optional: adjust the module (X) dimension for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Save the barcode image as PNG.
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated barcode for \"{codeText}\" at: {filePath}");
        }

        Console.WriteLine($"All barcodes saved to: {outputFolder}");
    }

    /// <summary>
    /// Creates a simple Excel workbook with sample barcode texts in the first column and saves it to the specified path.
    /// </summary>
    /// <param name="path">Full file path where the workbook will be saved.</param>
    static void CreateSampleExcel(string path)
    {
        var wb = new Workbook();
        var ws = wb.Worksheets[0];

        // Sample barcode texts to be written to the worksheet.
        string[] samples = { "ABC123", "987654321", "HelloWorld", "20231202", "Aspose" };

        // Populate the first column with the sample values.
        for (int i = 0; i < samples.Length; i++)
        {
            ws.Cells[i, 0].PutValue(samples[i]);
        }

        // Save the workbook in XLSX format.
        wb.Save(path, SaveFormat.Xlsx);
    }
}