name: build

on:
  push:
  workflow_dispatch:

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '6.0.x'

      - name: Build
        run: dotnet build GoldBot.csproj -c Release

      - name: Upload artifact
        uses: actions/upload-artifact@v4
        with:
          name: GoldBot
          path: bin/Release/**/GoldBot.dll
