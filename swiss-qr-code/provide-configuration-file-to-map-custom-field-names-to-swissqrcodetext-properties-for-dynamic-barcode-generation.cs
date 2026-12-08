// Title: Dynamic Swiss QR Code Generation Using Configurable Field Mapping
// Description: Demonstrates how to map custom field names from a configuration file to Aspose.BarCode's SwissQRCodetext properties, enabling flexible QR bill creation.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on Swiss QR Code (QR‑Bill) creation. It showcases the use of SwissQRCodetext, ComplexBarcodeGenerator, and related parameter settings. Developers often need to populate QR‑Bill data dynamically from external sources such as files or databases, and this pattern illustrates a common approach for mapping external fields to the API's object model.
// Prompt: Provide a configuration file to map custom field names to SwissQRCodetext properties for dynamic barcode generation.
// Tags: barcode, swissqr, configuration, dynamic, generation, aspose.barcode, complexbarcode, qr

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that reads a configuration file and a data file,
/// maps the data to a <see cref="SwissQRCodetext"/> object, and generates a Swiss QR Code image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define file paths for configuration, data, and output image.
        // --------------------------------------------------------------------
        string configPath = Path.Combine(Path.GetTempPath(), "SwissQRConfig.txt");
        string dataPath   = Path.Combine(Path.GetTempPath(), "SwissQRData.txt");
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissQRBill.png");

        // --------------------------------------------------------------------
        // Create a default configuration file if it does not exist.
        // The file maps custom field names to SwissQRCodetext property paths.
        // --------------------------------------------------------------------
        if (!File.Exists(configPath))
        {
            using (var writer = new StreamWriter(configPath))
            {
                writer.WriteLine("Version=Bill.Version");
                writer.WriteLine("Account=Bill.Account");
                writer.WriteLine("Amount=Bill.Amount");
                writer.WriteLine("Currency=Bill.Currency");
                writer.WriteLine("Reference=Bill.Reference");
                writer.WriteLine("CreditorName=Bill.Creditor.Name");
                writer.WriteLine("CreditorStreet=Bill.Creditor.Street");
                writer.WriteLine("CreditorHouseNo=Bill.Creditor.HouseNo");
                writer.WriteLine("CreditorPostalCode=Bill.Creditor.PostalCode");
                writer.WriteLine("CreditorTown=Bill.Creditor.Town");
                writer.WriteLine("CreditorCountryCode=Bill.Creditor.CountryCode");
                writer.WriteLine("DebtorName=Bill.Debtor.Name");
                writer.WriteLine("DebtorStreet=Bill.Debtor.Street");
                writer.WriteLine("DebtorHouseNo=Bill.Debtor.HouseNo");
                writer.WriteLine("DebtorPostalCode=Bill.Debtor.PostalCode");
                writer.WriteLine("DebtorTown=Bill.Debtor.Town");
                writer.WriteLine("DebtorCountryCode=Bill.Debtor.CountryCode");
            }
        }

        // --------------------------------------------------------------------
        // Create a default data file if it does not exist.
        // The file contains actual values for the fields defined in the config.
        // --------------------------------------------------------------------
        if (!File.Exists(dataPath))
        {
            using (var writer = new StreamWriter(dataPath))
            {
                writer.WriteLine("Version=V2_0");
                writer.WriteLine("Account=CH4431999123000889012");
                writer.WriteLine("Amount=1000.25");
                writer.WriteLine("Currency=CHF");
                writer.WriteLine("Reference=210000000003139471430009017");
                writer.WriteLine("CreditorName=Muster & Söhne");
                writer.WriteLine("CreditorStreet=Musterstrasse");
                writer.WriteLine("CreditorHouseNo=12b");
                writer.WriteLine("CreditorPostalCode=8200");
                writer.WriteLine("CreditorTown=Zürich");
                writer.WriteLine("CreditorCountryCode=CH");
                writer.WriteLine("DebtorName=Muster AG");
                writer.WriteLine("DebtorStreet=Musterstrasse");
                writer.WriteLine("DebtorHouseNo=1");
                writer.WriteLine("DebtorPostalCode=3030");
                writer.WriteLine("DebtorTown=Bern");
                writer.WriteLine("DebtorCountryCode=CH");
            }
        }

        // --------------------------------------------------------------------
        // Load the configuration mapping (custom field -> property path) into a dictionary.
        // --------------------------------------------------------------------
        var configMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(configPath))
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains("=")) continue;
            var parts = line.Split(new[] { '=' }, 2);
            configMap[parts[0].Trim()] = parts[1].Trim();
        }

        // --------------------------------------------------------------------
        // Load the actual data values into a dictionary.
        // --------------------------------------------------------------------
        var dataMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(dataPath))
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains("=")) continue;
            var parts = line.Split(new[] { '=' }, 2);
            dataMap[parts[0].Trim()] = parts[1].Trim();
        }

        // --------------------------------------------------------------------
        // Instantiate the Swiss QR Code text object that will hold the bill data.
        // --------------------------------------------------------------------
        var swissQr = new SwissQRCodetext();

        // --------------------------------------------------------------------
        // Apply each data value to the corresponding property based on the configuration.
        // --------------------------------------------------------------------
        foreach (var kvp in dataMap)
        {
            if (!configMap.TryGetValue(kvp.Key, out string propertyPath))
                continue; // No mapping defined for this key.

            string value = kvp.Value;
            switch (propertyPath)
            {
                case "Bill.Version":
                    // Map version string to the appropriate enum value.
                    if (value.Equals("V2_0", StringComparison.OrdinalIgnoreCase))
                        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
                    break;

                case "Bill.Account":
                    swissQr.Bill.Account = value;
                    break;

                case "Bill.Amount":
                    if (decimal.TryParse(value, out decimal amount))
                        swissQr.Bill.Amount = amount;
                    break;

                case "Bill.Currency":
                    swissQr.Bill.Currency = value;
                    break;

                case "Bill.Reference":
                    swissQr.Bill.Reference = value;
                    break;

                case "Bill.Creditor.Name":
                    swissQr.Bill.Creditor.Name = value;
                    break;

                case "Bill.Creditor.Street":
                    swissQr.Bill.Creditor.Street = value;
                    break;

                case "Bill.Creditor.HouseNo":
                    swissQr.Bill.Creditor.HouseNo = value;
                    break;

                case "Bill.Creditor.PostalCode":
                    swissQr.Bill.Creditor.PostalCode = value;
                    break;

                case "Bill.Creditor.Town":
                    swissQr.Bill.Creditor.Town = value;
                    break;

                case "Bill.Creditor.CountryCode":
                    swissQr.Bill.Creditor.CountryCode = value;
                    break;

                case "Bill.Debtor.Name":
                    swissQr.Bill.Debtor.Name = value;
                    break;

                case "Bill.Debtor.Street":
                    swissQr.Bill.Debtor.Street = value;
                    break;

                case "Bill.Debtor.HouseNo":
                    swissQr.Bill.Debtor.HouseNo = value;
                    break;

                case "Bill.Debtor.PostalCode":
                    swissQr.Bill.Debtor.PostalCode = value;
                    break;

                case "Bill.Debtor.Town":
                    swissQr.Bill.Debtor.Town = value;
                    break;

                case "Bill.Debtor.CountryCode":
                    swissQr.Bill.Debtor.CountryCode = value;
                    break;

                default:
                    // Unknown property path; safely ignore.
                    break;
            }
        }

        // --------------------------------------------------------------------
        // Generate the Swiss QR Code image using ComplexBarcodeGenerator.
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Swiss QR Code generated at: {outputPath}");
    }
}