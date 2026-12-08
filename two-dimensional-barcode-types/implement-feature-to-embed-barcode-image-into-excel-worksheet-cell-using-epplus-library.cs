// Title: Embed Barcode Image into Excel Worksheet Cell
// Description: Demonstrates generating a Code128 barcode with Aspose.BarCode and inserting it into a specific cell of an Excel workbook using Aspose.Cells.
// Category-Description: This example belongs to the Aspose.BarCode image generation and Aspose.Cells integration category. It shows how to use BarcodeGenerator to create barcode images and how to embed those images into Excel worksheets via the Pictures collection. Developers often need to automate report generation, inventory sheets, or labeling documents where barcodes must appear directly in spreadsheet cells.
// Prompt: Implement feature to embed barcode image into Excel worksheet cell using EPPlus library.
// Tags: code128, barcode generation, png, excel, aspose.cells, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Cells;
using Aspose.Cells.Drawing;

/// <summary>
/// Example program that creates a barcode image and embeds it into an Excel worksheet cell.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a Code128 barcode, inserts it into a worksheet cell, and saves the workbook.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output Excel file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "BarcodeInExcel.xlsx");

        // Create a new Excel workbook and get the first worksheet.
        Workbook workbook = new Workbook();
        Worksheet worksheet = workbook.Worksheets[0];

        // Define the target cell coordinates (zero‑based indices).
        int targetRow = 1;      // second row
        int targetColumn = 1;   // second column

        // Generate a barcode image using Aspose.BarCode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set a high resolution for better image quality.
            generator.Parameters.Resolution = 300;

            // Save the generated barcode to a memory stream in PNG format.
            using (MemoryStream barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0; // Reset stream position for reading.

                // Insert the barcode image into the worksheet, covering the target cell.
                int pictureIndex = worksheet.Pictures.Add(targetRow, targetColumn, targetRow + 1, targetColumn + 1, barcodeStream);
                Picture picture = worksheet.Pictures[pictureIndex];
                picture.Placement = PlacementType.MoveAndSize; // Ensure the image moves/resizes with the cell.
            }
        }

        // Save the workbook to the specified file path in XLSX format.
        workbook.Save(outputPath, SaveFormat.Xlsx);
        Console.WriteLine($"Excel file saved to: {outputPath}");
    }
}