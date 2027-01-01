# htool

## Summary


## Requirements

The tool requires the .NET 10 runtime (or SDK) installed on the machine.

## Installation

Use the following command to install `dotnet-htool`:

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
    htool run .
    htool run . *.*
    htool run . *.html ./dist
    htool run . -w

OPTIONS:
    -h, --help       Prints help information
    -v, --version    Prints version information

COMMANDS:
    run    Merges file contents in the given directory using replacements
```

A simple and secure way to test the tool is to perform a 

```shell
htool run
```

The output would look something like this:

```shell

```

## About DEVDEER

DEVDEER is a company from Magdeburg, Germany which is specialized in consulting, project management and development. We
are very focussed on Microsoft Azure as a platform to run our products and solutions in the cloud. So all of our backend
components usually runs in this environment and is developed using .NET. In the frontend area we are using react and a
huge bunch of packages to build our UIs.

You can find us online:

[![Website](https://img.shields.io/badge/Website-devdeer.com-304CF4?style=for-the-badge&logo=google-chrome&logoColor=white)](https://devdeer.com)

[![GitHub](https://img.shields.io/badge/GitHub-devdeer-1E2044?style=for-the-badge&logo=github)](https://github.com/devdeer)
![GitHub Org's stars](https://img.shields.io/github/stars/devdeer?style=for-the-badge&color=dfb043)

[![YouTube](https://img.shields.io/badge/YouTube-DEVDEER_STORIES-7CC3CD?style=for-the-badge&logo=youtube&logoColor=white&label=DEVDEER-STORIES)](https://m.youtube.com/@DEVDEER-STORIES)
[![YouTube](https://img.shields.io/badge/YouTube-Real_Coding_Freaks-7CC3CD?style=for-the-badge&logo=youtube&logoColor=white&label=codingfreaks)](https://m.youtube.com/@real-codingfreaks)


