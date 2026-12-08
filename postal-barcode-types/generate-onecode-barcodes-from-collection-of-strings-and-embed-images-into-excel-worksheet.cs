// Title: Generate OneCode barcodes and embed into Excel
// Description: Demonstrates creating OneCode barcodes from a set of strings, saving them as PNG images, and inserting them into an Excel worksheet using Aspose.BarCode and Aspose.Cells.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.OneCode to produce barcode images, and how to embed those images into a spreadsheet via Aspose.Cells. Typical use cases include batch creation of barcode labels and automated report generation where barcodes need to be displayed alongside data. Developers often need to customize dimensions, export formats, and place images programmatically in Excel files.
// Prompt: Generate OneCode barcodes from a collection of strings and embed the images into an Excel worksheet.
// Tags: onecode, barcode, generation, excel, aspose.barcode, aspose.cells, png, image embedding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Cells;
using Aspose.Cells.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates OneCode barcodes from a list of strings
/// and embeds the resulting PNG images into an Excel worksheet.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates barcodes, inserts them into a workbook,
    /// and saves the workbook to a file.
    /// </summary>
    static void Main()
    {
        // Collection of strings to be encoded as OneCode barcodes.
        string[] codes = new string[]
        {
            "12345678901234567890",
            "1234567890123456789012345",
            "12345678901234567890123456789",
            "1234567890123456789012345678901"
        };

        // Create a new Excel workbook in memory.
        using (var workbook = new Workbook())
        {
            // Use the first worksheet for inserting barcode images.
            var worksheet = workbook.Worksheets[0];

            // Iterate over each code, generate a barcode, and embed it.
            for (int i = 0; i < codes.Length; i++)
            {
                // Initialize the barcode generator for OneCode symbology.
                using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codes[i]))
                {
                    // Configure barcode appearance.
                    generator.Parameters.Barcode.XDimension.Pixels = 4;
                    generator.Parameters.Barcode.BarHeight.Pixels = 50;

                    // Render the barcode to a memory stream as PNG.
                    using (var ms = new MemoryStream())
                    {
                        generator.Save(ms, BarCodeImageFormat.Png);
                        ms.Position = 0; // Reset stream position for reading.

                        // Add the PNG image to the worksheet at column i, row 0.
                        int pictureIdx = worksheet.Pictures.Add(i, 0, ms);
                        var picture = worksheet.Pictures[pictureIdx];

                        // Set the picture to float freely (not tied to cell size).
                        picture.Placement = PlacementType.FreeFloating;
                    }
                }
            }

            // Define the output file path in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCodeBarcodes.xlsx");

            // Save the workbook as an XLSX file.
            workbook.Save(outputPath, SaveFormat.Xlsx);
            Console.WriteLine($"Excel file saved to: {outputPath}");
        }
    }
}