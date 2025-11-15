---
external help file: MPD.dll-Help.xml
Module Name: MPD
online version:
schema: 2.0.0
---

# New-Partition

## SYNOPSIS
Creates a new partition on the MPD server.

## SYNTAX

```
New-Partition [-Name] <String> [-ProgressAction <ActionPreference>] [<CommonParameters>]
```

## DESCRIPTION
Creates a new partition on the MPD server. The partition name must not already exist.

## EXAMPLES

### Example 1
```powershell
# Create a partition named 'bedroom'
New-Partition bedroom
```

## PARAMETERS

### -Name
The partition name to create

```yaml
Type: String
Parameter Sets: (All)
Aliases:

Required: True
Position: 0
```

## INPUTS

### None

## OUTPUTS

### System.Void

## NOTES

## RELATED LINKS
