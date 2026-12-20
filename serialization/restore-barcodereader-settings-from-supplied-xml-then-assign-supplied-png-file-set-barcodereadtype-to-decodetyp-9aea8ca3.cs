using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        string xmlPath = "readerSettings.xml";
        string pngPath = "barcode.png";
        string jsonPath = "decoded.json";

        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        if (!File.Exists(pngPath))
        {
            Console.WriteLine($"PNG file not found: {pngPath}");
            return;
        }

        // Load settings from XML
        using (var tempReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Capture any needed settings (example: StripFNC)
            bool stripFnc = tempReader.BarcodeSettings.StripFNC;

            // Create reader with image and specific decode type
            using (var reader = new BarCodeReader(pngPath, DecodeType.DataMatrix))
            {
                // Apply captured settings
                reader.BarcodeSettings.StripFNC = stripFnc;

                // Set high quality preset
                reader.QualitySettings = QualitySettings.HighQuality;

                // Read barcodes
                BarCodeResult[] results = reader.ReadBarCodes();

                var codeTexts = new List<string>();
                foreach (var result in results)
                {
                    if (!string.IsNullOrEmpty(result.CodeText))
                    {
                        codeTexts.Add(result.CodeText);
                    }
                }

                // Serialize to JSON
                string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, json);

                Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to {jsonPath}");
            }
        }
    }
}