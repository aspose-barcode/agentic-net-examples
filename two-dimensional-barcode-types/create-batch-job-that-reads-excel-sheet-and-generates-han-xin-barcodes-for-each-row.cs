// Title: Generate Han Xin barcodes from Excel and embed them into the workbook
// Description: This example reads an Excel file, creates a Han Xin barcode for each row's text, and inserts the barcode image into the same worksheet.
// Category-Description: Demonstrates batch barcode generation using Aspose.BarCode together with Aspose.Cells. The example shows how to read data from an Excel sheet, generate barcodes with the BarcodeGenerator class, and embed the resulting images as pictures in the worksheet. Typical use cases include creating product labels, inventory sheets, or any scenario where barcodes need to be produced from tabular data.
// Prompt: Create a batch job that reads an Excel sheet and generates Han Xin barcodes for each row.
// Tags: hanxin, barcode, generation, excel, aspose.cells, aspose.barcode, image, batch

using System;
using System.IO;
using Aspose.Cells;
using Aspose.Cells.Drawing;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates reading an Excel file, generating Han Xin barcodes for each row,
/// and embedding the barcode images back into the worksheet.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a sample Excel file if needed,
    /// processes each row to generate a barcode, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define input and output Excel file paths
        string inputPath = "input.xlsx";
        string outputPath = "output.xlsx";

        // If the input file does not exist, create a sample workbook with test data
        if (!File.Exists(inputPath))
        {
            var sampleWorkbook = new Workbook();
            var sheet = sampleWorkbook.Worksheets[0];
            sheet.Cells[0, 0].PutValue("CodeText");          // Header
            sheet.Cells[1, 0].PutValue("12345");            // Numeric string
            sheet.Cells[2, 0].PutValue("ABC123");           // Alphanumeric
            sheet.Cells[3, 0].PutValue("汉字测试");          // Chinese characters
            sampleWorkbook.Save(inputPath);
            Console.WriteLine($"Created sample Excel file at {Path.GetFullPath(inputPath)}");
        }

        // Load the workbook and get the first worksheet
        var workbook = new Workbook(inputPath);
        var worksheet = workbook.Worksheets[0];
        int maxRow = worksheet.Cells.MaxDataRow; // Determine the last row with data

        // Iterate over each data row (skip header at row 0)
        for (int row = 1; row <= maxRow; row++)
        {
            // Retrieve and trim the code text from column A
            string codeText = worksheet.Cells[row, 0].StringValue?.Trim();
            if (string.IsNullOrEmpty(codeText))
                continue; // Skip empty cells

            // Generate a Han Xin barcode image for the current code text
            using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
            {
                using (var bitmap = generator.GenerateBarCodeImage())
                {
                    // Save the bitmap to a memory stream in PNG format
                    using (var ms = new MemoryStream())
                    {
                        bitmap.Save(ms, Aspose.Drawing.Imaging.ImageFormat.Png);
                        ms.Position = 0;

                        // Insert the barcode image into column B of the current row
                        int pictureIndex = worksheet.Pictures.Add(row, 1, ms);
                        var picture = worksheet.Pictures[pictureIndex];
                        picture.Placement = PlacementType.FreeFloating;
                    }
                }
            }
        }

        // Save the modified workbook with embedded barcodes
        workbook.Save(outputPath);
        Console.WriteLine($"Barcodes embedded and saved to {Path.GetFullPath(outputPath)}");
    }
}