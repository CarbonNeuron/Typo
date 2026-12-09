# Typo

Typo rearranges letters within words to generate test prompts for LLMs. It preserves punctuation, numbers, and whitespace. Use the same text, level, and seed to reproduce a test prompt.

## Install system-wide on Linux

Build with the .NET 10 SDK and an authenticated GitHub CLI. These commands target 64-bit Intel and AMD systems. On 64-bit ARM, replace each `linux-x64` with `linux-arm64`.

```bash
gh repo clone CarbonNeuron/Typo
cd Typo
dotnet publish -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -o publish/linux-x64
sudo install -D -m 0755 publish/linux-x64/Typo /usr/local/bin/typo
typo --help
```

The executable includes the .NET runtime. You can run `typo` from any directory on a system with `/usr/local/bin` on its `PATH`.

To upgrade, run `git pull` in the existing checkout and repeat the publish and install commands. To uninstall, run `sudo rm /usr/local/bin/typo`.

## Usage

Run `typo` in a terminal to type or paste a line and choose a level. Pass a quoted string or pipe a file to process text directly.

```bash
typo --level heavy --seed 42 "Can you still understand what I am saying?"
typo --level medium --seed 42 < prompt.txt > prompt-with-typos.txt
```

- **Light** swaps neighboring letters in about 35% of words with at least three letters.
- **Medium** targets about 75% of words with at least three letters. It keeps the first and last letters in place when it can scramble the interior.
- **Heavy** is the default. It rearranges every word with at least two distinct letters.
