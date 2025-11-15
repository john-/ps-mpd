---
external help file: MPD.dll-Help.xml
Module Name: MPD
online version:
schema: 2.0.0
---

# Remove-Partition

## SYNOPSIS
Deletes a partition from the MPD server.

## SYNTAX

```
Remove-Partition [-Name] <String> [-ProgressAction <ActionPreference>] [<CommonParameters>]
```

## DESCRIPTION
Deletes an existing partition from the MPD server. The partition name must exist. The partition must be empty (no connected clients and no outputs).

## EXAMPLES

### Example 1
```powershell
# Delete partition named 'bedroom'
Remove-Partition bedroom
```

## PARAMETERS

### -Name
The partition name to delete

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
