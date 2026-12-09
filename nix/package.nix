{
  lib,
  stdenv,
  buildDotnetModule,
  dotnetCorePackages,
  fetchFromGitHub,
  rustPlatform,
  autoPatchelfHook,
  nix-update-script,
  alsa-lib,
  dbus,
  fontconfig,
  freetype,
  glib,
  gst_all_1,
  icu,
  libGL,
  libICE,
  libSM,
  libX11,
  libXcomposite,
  libXcursor,
  libXdamage,
  libXext,
  libXfixes,
  libXi,
  libXrandr,
  libXrender,
  libxkbcommon,
  libdrm,
  libpulseaudio,
  mesa,
  openssl,
  vulkan-loader,
  wayland,
  zlib,
}:

let
  runtimeLibraries = [
    alsa-lib
    dbus
    fontconfig
    freetype
    glib
    gst_all_1.gstreamer
    gst_all_1.gst-plugins-base
    icu
    libGL
    libICE
    libSM
    libX11
    libXcomposite
    libXcursor
    libXdamage
    libXext
    libXfixes
    libXi
    libXrandr
    libXrender
    libxkbcommon
    libdrm
    libpulseaudio
    mesa
    openssl
    vulkan-loader
    wayland
    zlib
  ];
in
buildDotnetModule (finalAttrs: {
  pname = "zerostrap";
  version = "1.1.3.7";

  src = fetchFromGitHub {
    owner = "KloBraticc";
    repo = "Zerostrap";
    tag = "v${finalAttrs.version}";
    fetchSubmodules = true;
    hash = "sha256-YQvMuL//uUuFKGaOMfuDWNHAfnHx1s0BjgzGfVLweug=";
  };

  projectFile = "src/Zerostrap.Cross/Zerostrap.Cross.csproj";
  nugetDeps = ./deps.json;

  dotnet-sdk = dotnetCorePackages.sdk_10_0;
  dotnet-runtime = null;
  selfContainedBuild = true;

  executables = [ "Zerostrap" ];

  nativeBuildInputs = [ autoPatchelfHook ];
  buildInputs = [ (lib.getLib stdenv.cc.cc) ] ++ runtimeLibraries;
  runtimeDeps = runtimeLibraries;
  autoPatchelfIgnoreMissingDeps = [ "*" ];

  preConfigure = ''
    dotnetFlags+=("-p:ZerostrapLinuxPackagingRoot=$PWD/.nix-artifacts/")
  '';

  dotnetBuildFlags = [ "-p:VoidImageLibrary=${finalAttrs.passthru.voidimage}/lib/libvoidimage.so" ];
  dotnetInstallFlags = [
    "-p:PublishSingleFile=false"
    "-p:IncludeAllContentForSelfExtract=false"
    "-p:DebugType=None"
    "-p:DebugSymbols=false"
    "-p:VoidImageLibrary=${finalAttrs.passthru.voidimage}/lib/libvoidimage.so"
  ];

  env = {
    ZEROSTRAP_VOIDIMAGE_NO_ZIG = "1";
    ZEROSTRAP_EDITOR_COMPILER = "${stdenv.cc}/bin/cc";
  };

  postInstall = ''
    for library in uc i18n data; do
      if [ -e $out/lib/zerostrap/libicu$library.so.72.1.0.3 ]; then
        ln -s libicu$library.so.72.1.0.3 $out/lib/zerostrap/libicu$library.so.72
      fi
    done
    install -Dm644 build/Packaging/Linux/zerostrap.desktop \
      $out/share/applications/io.github.KloBraticc.Zerostrap.desktop
    substituteInPlace $out/share/applications/io.github.KloBraticc.Zerostrap.desktop \
      --replace-fail "Exec=zerostrap" "Exec=$out/bin/zerostrap"
    install -Dm644 src/Zerostrap.App/Zerostrap.png \
      $out/share/icons/hicolor/256x256/apps/io.github.KloBraticc.Zerostrap.png
    install -Dm644 build/Packaging/Linux/io.github.KloBraticc.Zerostrap.metainfo.xml \
      $out/share/metainfo/io.github.KloBraticc.Zerostrap.metainfo.xml
  '';

  postFixup = ''
    ln -s Zerostrap $out/bin/zerostrap
  '';

  passthru = {
    voidimage = rustPlatform.buildRustPackage {
      pname = "voidimage";
      inherit (finalAttrs) version src;
      cargoRoot = "native/voidimage";
      buildAndTestSubdir = "native/voidimage";
      cargoLock.lockFile = "${finalAttrs.src}/native/voidimage/Cargo.lock";
      doCheck = false;
    };
    updateScript = nix-update-script { };
  };

  meta = {
    description = "Roblox bootstrapper that launches Roblox through Sober on Linux";
    homepage = "https://github.com/zeeroc12/Zerostrap";
    changelog = "https://github.com/zeeroc12/Zerostrap/releases/tag/v${finalAttrs.version}";
    license = lib.licenses.gpl3Only;
    mainProgram = "zerostrap";
    platforms = [
      "x86_64-linux"
      "aarch64-linux"
    ];
  };
})
