[![Donate to the original developers](https://img.shields.io/badge/Donate-Original%20Developers-brightgreen.svg)](http://klocmansoftware.weebly.com/donate.html)
[![GitHub release](https://img.shields.io/github/release/VizionG/Bulk-Crap-Uninstaller.svg)](https://github.com/VizionG/Bulk-Crap-Uninstaller/releases)
[![License](https://img.shields.io/github/license/VizionG/Bulk-Crap-Uninstaller.svg)](https://github.com/VizionG/Bulk-Crap-Uninstaller/blob/master/Licence.txt)
[![Maintained by VizionG](https://img.shields.io/badge/Maintained%20by-VizionG-blue.svg)](https://github.com/VizionG)

# Bulk Crap Uninstaller Community Edition

**A community-maintained evolution of Bulk Crap Uninstaller, bringing a refreshed Windows experience while preserving the original application's powerful uninstall capabilities.**

The **Bulk Crap Uninstaller Community Edition (BCU Community)** is an independent community fork of the original [Bulk Crap Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller), maintained by [VizionG](https://github.com/VizionG).

Built upon the original project's proven uninstall engine, this edition aims to give BCU a more modern identity, a refreshed interface and an improved overall user experience, while preserving the functionality that made the original application popular.

The goal is simple: **keep everything that makes BCU useful, while giving it a fresh look and continuing its development within the community.**

## What's different in the Community Edition?

The Community Edition focuses on modernizing the application and giving the project a distinct identity without losing sight of its original purpose.

- **Community-driven development** – An independently maintained fork with its own development direction and release cycle.
- **Modernized interface** – A refreshed user interface inspired by the visual language of modern Windows.
- **Dark mode** – A redesigned dark appearance with improved contrast and readability.
- **Windows-inspired styling** – Updated menus, controls, layouts and visual elements.
- **Community Edition branding** – A distinct identity throughout the application.
- **Independent releases** – Dedicated installers and portable builds distributed through this repository.
- **Original uninstall engine** – Retains the core functionality and uninstall capabilities of the upstream project.

The Community Edition remains a work in progress. Improvements, refinements and fixes are introduced as development continues.

## About Bulk Crap Uninstaller

Bulk Crap Uninstaller is a free and open-source program uninstaller for Windows. It excels at removing large numbers of applications with minimal user input.

It can:

- Detect and remove applications, including orphaned installations.
- Clean up leftover files and registry entries.
- Uninstall multiple applications in batches.
- Automatically run uninstallers using predefined lists.
- Detect and manage applications installed through different installation systems.
- Handle Windows Store applications, Steam games and Windows features.
- Support a wide range of uninstall technologies, including NSIS, Inno Setup and Windows Installer (MSI).

Although originally designed with IT professionals in mind, BCU can be used by anyone with a basic understanding of how applications are installed and removed in Windows.

## Download

<https://github.com/VizionG/Bulk-Crap-Uninstaller/releases>

The official Community Edition downloads are published exclusively through this fork's GitHub Releases.

Available packages:

| Package | Description |
|---|---|
| **Setup** | Standard Windows installer. Installs the application like a regular Windows program. |
| **Portable** | Self-contained version that includes the required .NET runtime. No separate .NET installation is needed. |

Both package types are intended to provide an easy way to use the Community Edition without having to compile the application yourself.

### Supported architectures

- Windows x64 (64-bit)
- Windows ARM64

The Community Edition does not currently target 32-bit Windows.

## System requirements

| Requirement | Details |
|---|---|
| Operating system | Windows 10 or later |
| Architecture | x64 or ARM64 |
| Framework | .NET 8 Desktop Runtime |
| Portable edition | Runtime included |

The Setup edition can install the required .NET runtime when necessary. The Portable edition includes its runtime and can run without a separate .NET installation.

## Original project and attribution

The Community Edition would not exist without the work of the original Bulk Crap Uninstaller developers.

This fork builds upon the original project's source code, uninstall engine and existing functionality. The original authors and contributors deserve recognition for creating and maintaining the software on which this edition is based.

- **Original project:** [Klocman/Bulk-Crap-Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller)
- **Original homepage:** [bcuninstaller.com](https://www.bcuninstaller.com/)
- **Community fork:** [VizionG/Bulk-Crap-Uninstaller](https://github.com/VizionG/Bulk-Crap-Uninstaller)

**Donations:** If you would like to financially support the original BCU developers, please use their original donation page:

[Donate to the original developers](http://klocmansoftware.weebly.com/donate.html)

Donations through this link support the original developers, not the Community Edition maintainer.

## Documentation and support

The Community Edition retains the original project's documentation as a reference for its functionality.

- [Original project homepage](https://www.bcuninstaller.com/)
- [Online documentation](https://htmlpreview.github.io/?https://github.com/Klocman/Bulk-Crap-Uninstaller/blob/master/doc/BCU_manual.html)
- [Community Edition releases](https://github.com/VizionG/Bulk-Crap-Uninstaller/releases)
- [Report a problem or request an improvement](https://github.com/VizionG/Bulk-Crap-Uninstaller/issues/new)

For issues specifically related to the Community Edition, please open an issue in this repository.

## Contributing

Contributions, suggestions, bug reports and improvements are welcome.

If you would like to help improve the Community Edition, you can:

- Report bugs and unexpected behaviour.
- Suggest new features and interface improvements.
- Submit fixes and improvements through pull requests.
- Help test new releases.

Please read the [contribution guidelines](CONTRIBUTING.md) before submitting changes.

## Compiling from source

Development is based on the original Bulk Crap Uninstaller source code, with Community Edition modifications maintained in this fork.

The project uses Visual Studio 2022 and the required .NET and C++ build components.

For release builds, refer to the GitHub Actions workflows and the repository's build configuration.

## License

The Community Edition is distributed under the **Apache License 2.0**, in accordance with the licensing terms of the original project.

It is free and open-source software and can be used in personal and commercial environments, provided the applicable license conditions are respected.

See [Licence.txt](Licence.txt) for the full license text.

## Screenshots

Screenshots of the application will be added here as the Community Edition interface continues to evolve.

![Bulk Crap Uninstaller Community Edition](../gh-pages/assets/1.png)

![Bulk Crap Uninstaller Community Edition](../gh-pages/assets/4.png)

---

**Bulk Crap Uninstaller Community Edition**  
Maintained by [VizionG](https://github.com/VizionG)  
Based on the original [Bulk Crap Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller).
