// Title: Generate PowerShell script for batch Mailmark barcode creation from CSV
// Description: Demonstrates how to programmatically create a temporary CSV file and a PowerShell script that uses Aspose.BarCode to generate Mailmark 2‑D barcode images for each row.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark. It shows how to work with the ComplexBarcodeGenerator, Mailmark2DCodetext, and related parameter classes to produce PNG images. Developers often need to automate bulk barcode creation from data sources like CSV files, and this snippet illustrates a typical workflow for scripting and integration.
// Prompt: Create a PowerShell script invoking the .NET library to batch convert CSV rows into individual Mailmark barcode images.
// Tags: mailmark, barcode, generation, csv, powershell, aspose.barcode, complexbarcode, png

using System;
using System.IO;
using System.Text;

/// <summary>
/// Demonstrates creating a PowerShell script that reads a CSV file and generates Mailmark 2D barcode images using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds a temporary working directory, writes a sample CSV, creates the PowerShell script, and outputs file locations.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "MailmarkBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define paths for the sample CSV file and the generated PowerShell script
        string csvPath = Path.Combine(workDir, "sample.csv");
        string psPath = Path.Combine(workDir, "GenerateMailmarkBarcodes.ps1");

        // Write a small sample CSV file with header and two data rows
        using (var csvWriter = new StreamWriter(csvPath, false, Encoding.UTF8))
        {
            csvWriter.WriteLine("UPUCountryID,InformationTypeID,VersionID,Class,SupplyChainID,ItemID,DestinationPostCodeAndDPS,RTSFlag,ReturnToSenderPostCode,CustomerContent");
            csvWriter.WriteLine("JGB ,0,1,1,384224,16563762,EF61AH8T ,0, ,CUSTOM");
            csvWriter.WriteLine("JGB ,0,1,1,384225,16563763,EF61BH9U ,0, ,CUSTOM2");
        }

        // Build the PowerShell script content that will generate Mailmark barcodes from the CSV
        var sb = new StringBuilder();
        sb.AppendLine("# PowerShell script to generate Mailmark 2D barcodes from CSV");
        sb.AppendLine("$assemblyPath = \"Aspose.BarCode.dll\"");
        sb.AppendLine("Add-Type -Path $assemblyPath");
        sb.AppendLine();
        sb.AppendLine($"$csvPath = \"{csvPath}\"");
        sb.AppendLine("$outDir = \"Barcodes\"");
        sb.AppendLine("if (-not (Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }");
        sb.AppendLine();
        sb.AppendLine("Import-Csv $csvPath | ForEach-Object {");
        sb.AppendLine("    $mailmark = New-Object Aspose.BarCode.ComplexBarcode.Mailmark2DCodetext");
        sb.AppendLine("    $mailmark.UPUCountryID = $_.UPUCountryID");
        sb.AppendLine("    $mailmark.InformationTypeID = $_.InformationTypeID");
        sb.AppendLine("    $mailmark.VersionID = $_.VersionID");
        sb.AppendLine("    $mailmark.Class = $_.Class");
        sb.AppendLine("    $mailmark.SupplyChainID = [int]$_.SupplyChainID");
        sb.AppendLine("    $mailmark.ItemID = [int]$_.ItemID");
        sb.AppendLine("    $mailmark.DestinationPostCodeAndDPS = $_.DestinationPostCodeAndDPS");
        sb.AppendLine("    $mailmark.RTSFlag = $_.RTSFlag");
        sb.AppendLine("    $mailmark.ReturnToSenderPostCode = $_.ReturnToSenderPostCode");
        sb.AppendLine("    $mailmark.CustomerContent = $_.CustomerContent");
        sb.AppendLine("    $mailmark.DataMatrixType = [Aspose.BarCode.ComplexBarcode.Mailmark2DType]::Type_7");
        sb.AppendLine();
        sb.AppendLine("    $generator = New-Object Aspose.BarCode.ComplexBarcode.ComplexBarcodeGenerator($mailmark)");
        sb.AppendLine("    $generator.Parameters.Barcode.XDimension.Pixels = 4");
        sb.AppendLine("    $outputPath = Join-Path $outDir (\"Mailmark_\" + $_.ItemID + \".png\")");
        sb.AppendLine("    $generator.Save($outputPath, [Aspose.BarCode.Generation.BarCodeImageFormat]::Png)");
        sb.AppendLine("}");
        sb.AppendLine();

        // Write the PowerShell script to the file system
        using (var psWriter = new StreamWriter(psPath, false, Encoding.UTF8))
        {
            psWriter.Write(sb.ToString());
        }

        // Output locations for verification
        Console.WriteLine("Working directory: " + workDir);
        Console.WriteLine("Sample CSV created at: " + csvPath);
        Console.WriteLine("PowerShell script created at: " + psPath);
        Console.WriteLine("Run the PowerShell script in the working directory to generate barcode images.");
    }
}