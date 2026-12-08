// Title: Barcode Quality Assessment Demo for Warehouse Inventory
// Description: Demonstrates generating Code128 barcodes, reading them, and capturing the ReadingQuality metric for each inventory item, then persisting the data as JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and retrieve the ReadingQuality property from BarCodeResult. Developers building inventory or warehouse management systems often need to validate barcode readability and store quality metrics alongside product records.
// Prompt: Integrate barcode quality assessment into a warehouse management system by storing ReadingQuality alongside inventory records.
// Tags: barcode, code128, generation, recognition, readingquality, json, inventory, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

namespace BarcodeQualityDemo
{
    /// <summary>
    /// Demonstrates barcode generation, recognition, and quality assessment for inventory items.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Generates barcodes for a list of inventory items, reads them back to obtain the reading quality,
        /// and saves the enriched inventory data to a JSON file.
        /// </summary>
        static void Main()
        {
            // Define a sample inventory with IDs and barcode values.
            var items = new List<InventoryItem>
            {
                new InventoryItem { Id = "Item001", Barcode = "1234567890" },
                new InventoryItem { Id = "Item002", Barcode = "ABCDEFGHIJ" },
                new InventoryItem { Id = "Item003", Barcode = "9876543210" }
            };

            // Process each inventory item individually.
            foreach (var item in items)
            {
                // Create a temporary file path for the barcode image.
                string imagePath = Path.Combine(Path.GetTempPath(), $"{item.Id}.png");

                // Generate a Code128 barcode image and save it as PNG.
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, item.Barcode))
                {
                    generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                    generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                    generator.Save(imagePath, BarCodeImageFormat.Png);
                }

                // Verify that the image was successfully created.
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine($"Failed to generate barcode for {item.Id}");
                    continue;
                }

                // Read the barcode from the image and capture its reading quality.
                using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results.Length > 0)
                    {
                        BarCodeResult result = results[0];
                        item.ReadingQuality = result.ReadingQuality;
                        Console.WriteLine($"Item: {item.Id}, Barcode: {item.Barcode}, ReadingQuality: {item.ReadingQuality}");
                    }
                    else
                    {
                        Console.WriteLine($"No barcode detected for {item.Id}");
                    }
                }

                // Clean up the temporary image file.
                try
                {
                    File.Delete(imagePath);
                }
                catch
                {
                    // Ignore any errors that occur during deletion.
                }
            }

            // Serialize the enriched inventory list to JSON and write it to a temporary file.
            string jsonPath = Path.Combine(Path.GetTempPath(), "inventory.json");
            string json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Inventory records saved to {jsonPath}");
        }
    }

    /// <summary>
    /// Represents an inventory item with an identifier, barcode value, and associated reading quality metric.
    /// </summary>
    class InventoryItem
    {
        public string Id { get; set; }
        public string Barcode { get; set; }
        public double ReadingQuality { get; set; }
    }
}