---
name: metadata
description: C# examples for Metadata using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Metadata

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Metadata** category.
This folder contains standalone C# examples for Metadata operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-macropdf417-png-retrieve-islinked-flag-and-write-flag-to-text-file.cs](./load-macropdf417-png-retrieve-islinked-flag-and-write-flag-to-text-file.cs) | `Pdf417Parameters` | Load the MacroPdf417 PNG, retrieve the IsLinked flag and write the flag to a text file. |
| [read-aztec-png-retrieve-isreaderinitialization-and-structuredappendbarcodeid-and-store-results-in-xml.cs](./read-aztec-png-retrieve-isreaderinitialization-and-structuredappendbarcodeid-and-store-results-in-xml.cs) | `AztecParameters`, `BarCodeReader` | Read the Aztec PNG, retrieve IsReaderInitialization and StructuredAppendBarcodeId and stor... |
| [read-code128-png-iterate-code128dataportions-to-collect-sub-type-and-data-and-write-to-json.cs](./read-code128-png-iterate-code128dataportions-to-collect-sub-type-and-data-and-write-to-json.cs) |  | Read the Code128 PNG, iterate Code128DataPortions to collect sub‑type and data and write t... |
| [read-databar-png-retrieve-is2dcompositecomponent-flag-and-record-value-in-text-file.cs](./read-databar-png-retrieve-is2dcompositecomponent-flag-and-record-value-in-text-file.cs) |  | Read the DataBar PNG, retrieve Is2DCompositeComponent flag and record the value in a text ... |
| [read-datamatrix-png-extract-isreaderprogramming-and-structuredappendfileid-and-write-to-json.cs](./read-datamatrix-png-extract-isreaderprogramming-and-structuredappendfileid-and-write-to-json.cs) | `DataMatrixParameters` | Read the DataMatrix PNG, extract IsReaderProgramming and StructuredAppendFileId and write ... |
| [read-datamatrix-png-retrieve-structuredappend-file-id-and-write-identifier-to-json.cs](./read-datamatrix-png-retrieve-structuredappend-file-id-and-write-identifier-to-json.cs) | `DataMatrixParameters` | Read the DataMatrix PNG, retrieve StructuredAppend file ID and write identifier to JSON. |
| [read-dotcode-png-extract-structuredappendmodebarcodescount-and-save-count-value-to-text-file.cs](./read-dotcode-png-extract-structuredappendmodebarcodescount-and-save-count-value-to-text-file.cs) | `BarCodeReader` | Read the DotCode PNG, extract StructuredAppendModeBarcodesCount and save count value to a ... |
| [read-dotcode-png-retrieve-isreaderinitialization-structuredappendmodebarcodescount-structuredappendmodebarcodeid-and-sav.cs](./read-dotcode-png-retrieve-isreaderinitialization-structuredappendmodebarcodescount-structuredappendmodebarcodeid-and-sav.cs) | `BarCodeReader` | Read the DotCode PNG, retrieve IsReaderInitialization, StructuredAppendModeBarcodesCount, ... |
| [read-ean13-png-extract-onedvalue-and-onedchecksum-and-save-both-to-json.cs](./read-ean13-png-extract-onedvalue-and-onedchecksum-and-save-both-to-json.cs) |  | Read the EAN13 PNG, extract OneD.Value and OneD.CheckSum and save both to JSON. |
| [read-gs1-composite-png-obtain-onedtype-onedcodetext-twodtype-twodcodetext-and-write-to-xml.cs](./read-gs1-composite-png-obtain-onedtype-onedcodetext-twodtype-twodcodetext-and-write-to-xml.cs) | `GS1CompositeBarParameters` | Read the GS1 Composite PNG, obtain OneDType, OneDCodeText, TwoDType, TwoDCodeText and writ... |
| [read-macropdf417-png-extract-pdf417extendedparameters-and-save-metadata-to-json-file.cs](./read-macropdf417-png-extract-pdf417extendedparameters-and-save-metadata-to-json-file.cs) | `Pdf417Parameters` | Read the MacroPdf417 PNG, extract Pdf417ExtendedParameters and save metadata to JSON file. |
| [read-maxicode-png-extract-mode-and-both-structuredappend-identifiers-and-export-to-json.cs](./read-maxicode-png-extract-mode-and-both-structuredappend-identifiers-and-export-to-json.cs) | `MaxiCodeStructuredCodetext` | Read the MaxiCode PNG, extract Mode and both StructuredAppend identifiers and export to JS... |
| [read-qr-png-extract-structuredappend-metadata-for-count-eight-and-export-to-json.cs](./read-qr-png-extract-structuredappend-metadata-for-count-eight-and-export-to-json.cs) | `QrParameters` | Read the QR PNG, extract StructuredAppend metadata for count eight and export to JSON. |
| [read-qr-png-extract-structuredappendmodebarcodesquantity-structuredappendmodebarcodeindex-structuredappendmodeparitydata.cs](./read-qr-png-extract-structuredappendmodebarcodesquantity-structuredappendmodebarcodeindex-structuredappendmodeparitydata.cs) | `QrParameters`, `BarCodeReader` | Read the QR PNG, extract StructuredAppendModeBarCodesQuantity, StructuredAppendModeBarCode... |
| [read-supplied-linked-pdf417-png-and-save-resultextendedpdf417islinked-to-text-file.cs](./read-supplied-linked-pdf417-png-and-save-resultextendedpdf417islinked-to-text-file.cs) | `Pdf417Parameters` | Read a supplied linked PDF417 PNG and save result.Extended.Pdf417.IsLinked to a text file. |
| [read-supplied-structuredappend-aztec-png-and-save-its-structuredappendfileid-to-text-file.cs](./read-supplied-structuredappend-aztec-png-and-save-its-structuredappendfileid-to-text-file.cs) | `AztecParameters` | Read a supplied structured-append Aztec PNG and save its StructuredAppendFileId to a text ... |

## Category Statistics
- Total examples: 16
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Pdf417Parameters`
- `AztecParameters`
- `BarCodeReader`
- `DataMatrixParameters`
- `GS1CompositeBarParameters`
- `MaxiCodeStructuredCodetext`
- `QrParameters`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 16
<!-- AUTOGENERATED:END -->
