// Title: Batch generate Mailmark 2D barcodes from CSV data
// Description: This example reads a CSV file containing Mailmark field values and creates a PNG image for each row using Aspose.BarCode's ComplexBarcodeGenerator.
// Category-Description: Demonstrates a typical Aspose.BarCode workflow for generating complex 2‑D barcodes (Mailmark) in bulk. It showcases reading structured data, mapping fields to the Mailmark2DCodetext class, configuring barcode parameters, and saving images. Developers working with postal barcodes, bulk barcode creation, or CSV‑driven automation will find this pattern useful.
// Prompt: Batch generate Mailmark barcodes from a CSV file containing multiple rows of field data.
// Tags: mailmark, barcode, generation, csv, aspose.barcode, complexbarcode, png, bulk

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates batch generation of Mailmark 2D barcodes from CSV data using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a sample CSV, reads rows, and generates barcode images.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample CSV
        string csvFolder = Path.Combine(Path.GetTempPath(), "MailmarkCsv_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(csvFolder);
        string csvPath = Path.Combine(csvFolder, "mailmark_data.csv");

        // Write sample CSV data (header + 5 rows)
        var sampleLines = new List<string>
        {
            "UPUCountryID,InformationTypeID,VersionID,Class,SupplyChainID,ItemID,DestinationPostCodeAndDPS,RTSFlag,ReturnToSenderPostCode,CustomerContent,DataMatrixType",
            "JGB ,0,1,1,123,1001,EF61AH8T ,0, ,CUST01,Type_7",
            "JGB ,0,1,1,124,1002,EF61AH8T ,0, ,CUST02,Type_9",
            "JGB ,0,1,1,125,1003,EF61AH8T ,0, ,CUST03,Type_29",
            "JGB ,0,1,1,126,1004,EF61AH8T ,0, ,CUST04,Type_7",
            "JGB ,0,1,1,127,1005,EF61AH8T ,0, ,CUST05,Type_9"
        };
        File.WriteAllLines(csvPath, sampleLines);

        // Create a dedicated output folder for generated barcodes
        string outputFolder = Path.Combine(Path.GetTempPath(), "MailmarkBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Read CSV and generate barcodes
        string[] allLines = File.ReadAllLines(csvPath);
        if (allLines.Length <= 1)
        {
            Console.WriteLine("CSV file contains no data rows.");
            return;
        }

        // Parse header to get column indices
        string[] headers = allLines[0].Split(',');
        var indexMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < headers.Length; i++)
        {
            indexMap[headers[i].Trim()] = i;
        }

        // Process each data row (limit to 5 rows for safety)
        int maxRows = Math.Min(5, allLines.Length - 1);
        for (int row = 1; row <= maxRows; row++)
        {
            string line = allLines[row];
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] fields = line.Split(',');

            // Helper to get field by name
            string GetField(string name) => indexMap.ContainsKey(name) ? fields[indexMap[name]].Trim() : string.Empty;

            // Populate Mailmark2DCodetext with values from the CSV row
            var mailmark2D = new Mailmark2DCodetext
            {
                UPUCountryID = GetField("UPUCountryID"),
                InformationTypeID = GetField("InformationTypeID"),
                VersionID = GetField("VersionID"),
                Class = GetField("Class")
            };

            if (int.TryParse(GetField("SupplyChainID"), out int supplyChainId))
                mailmark2D.SupplyChainID = supplyChainId;

            if (int.TryParse(GetField("ItemID"), out int itemId))
                mailmark2D.ItemID = itemId;

            mailmark2D.DestinationPostCodeAndDPS = GetField("DestinationPostCodeAndDPS");
            mailmark2D.RTSFlag = GetField("RTSFlag");
            mailmark2D.ReturnToSenderPostCode = GetField("ReturnToSenderPostCode");
            mailmark2D.CustomerContent = GetField("CustomerContent");

            // Parse DataMatrixType enum; fallback to Type_7 if parsing fails
            string typeStr = GetField("DataMatrixType");
            if (Enum.TryParse<Mailmark2DType>(typeStr, out var dmType))
                mailmark2D.DataMatrixType = dmType;
            else
                mailmark2D.DataMatrixType = Mailmark2DType.Type_7;

            // Generate barcode image and save as PNG
            string outputPath = Path.Combine(outputFolder, $"Mailmark_{row}.png");
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated barcode {row}: {outputPath}");
        }

        Console.WriteLine("Batch generation completed.");
    }
}