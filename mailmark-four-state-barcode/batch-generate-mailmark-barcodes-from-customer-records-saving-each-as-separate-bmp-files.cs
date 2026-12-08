// Title: Batch generation of Mailmark barcodes to BMP files
// Description: Demonstrates how to create Mailmark 2‑D barcodes for multiple customer records and save each barcode as an individual BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It shows the use of ComplexBarcodeGenerator, Mailmark2DCodetext, and related parameter settings to produce high‑resolution BMP output. Developers needing to generate large numbers of Mailmark barcodes for mailing or logistics workflows can adapt this pattern.
// Prompt: Batch generate Mailmark barcodes from customer records, saving each as separate BMP files.
// Tags: mailmark, barcode, batch, bmp, complexbarcodegenerator, aspose.barcode, generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

namespace MailmarkBatchGenerator
{
    /// <summary>
    /// Represents a single customer's data required to build a Mailmark 2‑D barcode.
    /// </summary>
    class CustomerRecord
    {
        public string UPUCountryID { get; set; }
        public string InformationTypeID { get; set; }
        public string VersionID { get; set; }
        public string Class { get; set; }
        public int SupplyChainID { get; set; }
        public int ItemID { get; set; }
        public string DestinationPostCodeAndDPS { get; set; }
        public string RTSFlag { get; set; }
        public string ReturnToSenderPostCode { get; set; }
        public string CustomerContent { get; set; }
        public Mailmark2DType DataMatrixType { get; set; }
    }

    /// <summary>
    /// Generates Mailmark barcodes for a list of customer records and saves each as a BMP file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point that creates sample records, builds Mailmark codetext, generates barcodes and writes them to disk.
        /// </summary>
        static void Main()
        {
            // Create a unique temporary output folder for the generated BMP files.
            string outputFolder = Path.Combine(Path.GetTempPath(), "MailmarkBatch_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(outputFolder);
            Console.WriteLine($"Output folder: {outputFolder}");

            // Sample customer records – in a real scenario these would come from a database or external source.
            List<CustomerRecord> records = new List<CustomerRecord>
            {
                new CustomerRecord
                {
                    UPUCountryID = "JGB ",
                    InformationTypeID = "0",
                    VersionID = "1",
                    Class = "1",
                    SupplyChainID = 384224,
                    ItemID = 16563762,
                    DestinationPostCodeAndDPS = "EF61AH8T ",
                    RTSFlag = "0",
                    ReturnToSenderPostCode = "QWE2 ",
                    CustomerContent = "CUST01",
                    DataMatrixType = Mailmark2DType.Type_7
                },
                new CustomerRecord
                {
                    UPUCountryID = "JGB ",
                    InformationTypeID = "0",
                    VersionID = "1",
                    Class = "1",
                    SupplyChainID = 384225,
                    ItemID = 16563763,
                    DestinationPostCodeAndDPS = "EF61AH8T ",
                    RTSFlag = "0",
                    ReturnToSenderPostCode = "QWE2 ",
                    CustomerContent = "CUST02",
                    DataMatrixType = Mailmark2DType.Type_9
                },
                new CustomerRecord
                {
                    UPUCountryID = "JGB ",
                    InformationTypeID = "0",
                    VersionID = "1",
                    Class = "1",
                    SupplyChainID = 384226,
                    ItemID = 16563764,
                    DestinationPostCodeAndDPS = "EF61AH8T ",
                    RTSFlag = "0",
                    ReturnToSenderPostCode = "QWE2 ",
                    CustomerContent = "CUST03",
                    DataMatrixType = Mailmark2DType.Type_29
                }
            };

            // Iterate over each record, generate the corresponding Mailmark barcode, and save it.
            foreach (CustomerRecord rec in records)
            {
                // Build the Mailmark2DCodetext object from the current record.
                Mailmark2DCodetext mailmark = new Mailmark2DCodetext
                {
                    UPUCountryID = rec.UPUCountryID,
                    InformationTypeID = rec.InformationTypeID,
                    VersionID = rec.VersionID,
                    Class = rec.Class,
                    SupplyChainID = rec.SupplyChainID,
                    ItemID = rec.ItemID,
                    DestinationPostCodeAndDPS = rec.DestinationPostCodeAndDPS,
                    RTSFlag = rec.RTSFlag,
                    ReturnToSenderPostCode = rec.ReturnToSenderPostCode,
                    CustomerContent = rec.CustomerContent,
                    DataMatrixType = rec.DataMatrixType
                };

                // Define the output file name and full path for the BMP image.
                string fileName = $"Mailmark_{rec.ItemID}.bmp";
                string filePath = Path.Combine(outputFolder, fileName);

                // Generate the barcode using ComplexBarcodeGenerator and save it as BMP.
                using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
                {
                    // Set the X‑dimension (module size) to 4 pixels for better readability.
                    generator.Parameters.Barcode.XDimension.Pixels = 4f;
                    generator.Save(filePath, BarCodeImageFormat.Bmp);
                }

                Console.WriteLine($"Generated: {filePath}");
            }

            Console.WriteLine("Batch generation completed.");
        }
    }
}