# Brawlalla SWZ Decompiler and Compiler

Allows decompiling and recompiling the `.swz` files in Brawlhalla.

### Usage
```
# Decrypt non-interactively (key as last arg if it parses as uint)
dotnet run -- --decompile game.swz 119026080

# Compile non-interactively
dotnet run -- --compile ./dump ./original.swz ./output.swz 119026080
```

### Building

```sh
dotnet publish --configuration Release

# AppImage
dotnet publish --configuration Release --runtime linux-x64 --self-contained true -o ./packaging/AppImage
cd packaging/AppImage
chmod +x *.sh
./AppImage.sh
```

## Credits
[barncastle](https://gist.github.com/barncastle/)
