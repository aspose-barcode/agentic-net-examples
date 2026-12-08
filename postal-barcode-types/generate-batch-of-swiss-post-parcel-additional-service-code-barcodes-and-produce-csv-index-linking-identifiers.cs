// Title: Generate Swiss Post Parcel Additional Service Barcodes and CSV Index
// Description: Creates PNG barcodes for Swiss Post Parcel additional service codes and builds a CSV file that maps each code to its abbreviation and image file.
// Category-Description: This example demonstrates batch barcode generation using Aspose.BarCode for the Swiss Post Parcel symbology. It showcases the BarcodeGenerator class with EncodeTypes.SwissPostParcel, configuring visual parameters, and saving images. Typical use cases include preparing shipping labels, service code documentation, and bulk barcode creation for logistics applications. Developers often need to generate multiple barcodes programmatically and maintain an index for downstream processing.
// Prompt: Generate a batch of Swiss Post Parcel additional service code barcodes and produce a CSV index linking identifiers.
// Tags: swisspost, parcel, barcode, generation, csv, aspose.barcode, png

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a set of Swiss Post Parcel additional service barcodes
/// and create a CSV index that links each service code to its abbreviation and image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcode images and writes an index CSV file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated files
        string outputFolder = Path.Combine(Path.GetTempPath(), "SwissPostAdditionalService_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define the list of service codes together with their human‑readable abbreviations
        var services = new List<(string Code, string Abbreviation)>
        {
            ("0203", "GAS"),
            ("0322", "RMP"),
            ("0327", "AR"),
            ("0328", "eAR"),
            ("0340", "-"),
            ("0341", "BLN"),
            ("0470", "ID+RMP"),
            ("0610", "CEC"),
            ("1007", "MIL"),
            ("2512", "")
        };

        // Prepare CSV header and collection for rows
        var csvLines = new List<string>();
        csvLines.Add("ServiceCode,Abbreviation,FileName");

        // Iterate over each service, generate its barcode, and record the CSV entry
        foreach (var service in services)
        {
            // Determine file name and full path for the barcode image
            string fileName = $"{service.Code}.png";
            string filePath = Path.Combine(outputFolder, fileName);

            // Generate the barcode using the Swiss Post Parcel symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, service.Code))
            {
                // Set visual parameters: module size and bar height
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save the barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Add a line to the CSV linking the code, abbreviation, and image file name
            csvLines.Add($"{service.Code},{service.Abbreviation},{fileName}");
        }

        // Write all CSV lines to an index file in the output folder
        string csvPath = Path.Combine(outputFolder, "index.csv");
        File.WriteAllLines(csvPath, csvLines);

        // Inform the user where the generated files are located
        Console.WriteLine("Barcodes and CSV index have been generated in:");
        Console.WriteLine(outputFolder);
    }
}