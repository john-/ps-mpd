---
external help file: MPD.dll-Help.xml
Module Name: MPD
online version:
schema: 2.0.0
---

# Set-Partition

## SYNOPSIS
Sets the MPD partition for subsequent commands.

## SYNTAX

```
Set-Partition [-Name] <String> [-ProgressAction <ActionPreference>] [<CommonParameters>]
```

## DESCRIPTION
Sets the MPD partition for subsequent commands. All cmdlets that create new connections will use the specified partition.

Specify 'default' to unset the partition and return to the default partition.

## EXAMPLES

### Example 1
```powershell
# Set partition to 'music'
Set-Partition music
# Subsequent commands will use the 'music' partition
Get-MPDStatus
```

### Example 2
```powershell
# Reset to default partition
Set-Partition default
```

## PARAMETERS

### -Name
The partition name to set, or 'default' to unset the partition

```yaml
Type: String
Parameter Sets: (All)
Aliases:

Required: True
Position: 0
Default value: None
Accept pipeline input: False
Accept wildcard characters: False
```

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

### System.Void

## NOTES

## RELATED LINKS
