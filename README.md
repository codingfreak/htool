[![CI](https://github.com/DEVDEER/dotnet-tocpm/actions/workflows/ci.yml/badge.svg)](https://github.com/DEVDEER/dotnet-tocpm/actions/workflows/ci.yml)
![](https://img.shields.io/nuget/v/devdeer.tools.tocpm)

# htool

Dotnet global tool to merge files based on

## Summary

## Requirements

The tool requires the .NET 10 runtime (or SDK) installed on the machine.

## Installation

Use the following command to install `htool`:

```shell
dotnet tool install -g codingfreaks.htool
```

After this command ran you can check the success by running:

```shell
htool -v
```

This should result in an output like this:

```shell
htool -v
1.0.0
```

## Usage

If you run the command without any params it will display the help information:

```shell
htool
USAGE:
    htool [OPTIONS] <COMMAND>

EXAMPLES:
    htool build .
    htool watch C:\temp\project

OPTIONS:
    -h, --help       Prints help information
    -v, --version    Prints version information

COMMANDS:
    build    Simulates the operation at the provided location and writes the results to the console
    watch     Executes a real run at the specified location

```
