---
external help file: MPD.dll-Help.xml
Module Name: MPD
online version:
schema: 2.0.0
---

# Get-Partitions

## SYNOPSIS
Lists all available partitions on the MPD server.

## SYNTAX

```
Get-Partitions [-ProgressAction <ActionPreference>] [<CommonParameters>]
```

## DESCRIPTION
Queries the MPD server and returns a list of all available partitions.

## EXAMPLES

### Example 1
```powershell
# List all available partitions
Get-Partitions
```

## PARAMETERS

### -ProgressAction
{{ Add description }}

```yaml
Type: ActionPreference
Parameter Sets: (All)
Aliases: proga

Required: False
Position: Named
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

## INPUTS

### None

## OUTPUTS

### System.String

A list of partition names.

## NOTES

## RELATED LINKS
