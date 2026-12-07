# Brawlalla SWZ Decompiler and Compiler

Allows decompiling and recompiling the `.swz` files in Brawlhalla.

### Usage (Non-interactive)
```
# Decrypt (decryption key as arg)
dotnet run -- --decompile game.swz 119026080

# Compile
dotnet run -- --compile ./Dump ./original.swz ./output.swz 119026080
```

### Building

```sh
dotnet publish --configuration Release

# AppImage
dotnet publish --configuration Release --self-contained true -o ./packaging/AppImage
cd packaging/AppImage
chmod +x *.sh
./AppImage.sh
```

## Credits
[barncastle](https://gist.github.com/barncastle/a21b62df945445b38daf91ede021a3ec)
[Anylinux-AppImages](https://github.com/pkgforge-dev/Anylinux-AppImages)
