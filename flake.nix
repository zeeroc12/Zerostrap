{
  description = "Zerostrap, a Roblox bootstrapper that launches Roblox through Sober on Linux";

  inputs.nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
  inputs.self.submodules = true;

  outputs =
    { self, nixpkgs }:
    let
      systems = [
        "x86_64-linux"
        "aarch64-linux"
      ];
      forAllSystems = f: nixpkgs.lib.genAttrs systems (system: f nixpkgs.legacyPackages.${system});
      version = builtins.head (
        builtins.elemAt (builtins.split "<ZerostrapVersion>([0-9.]+)</ZerostrapVersion>" (builtins.readFile ./Directory.Build.props)) 1
      );
    in
    {
      packages = forAllSystems (pkgs: rec {
        zerostrap = pkgs.callPackage ./nix/package.nix { };
        zerostrap-git = zerostrap.overrideAttrs {
          inherit version;
          src = self;
        };
        default = zerostrap;
      });

      nixosModules.default = import ./nix/nixos-module.nix self;
      nixosModules.zerostrap = self.nixosModules.default;

      homeModules.default = import ./nix/home-module.nix self;
      homeModules.zerostrap = self.homeModules.default;
      homeManagerModules = self.homeModules;

      overlays.default = final: prev: {
        zerostrap = self.packages.${final.stdenv.hostPlatform.system}.zerostrap;
      };

      devShells = forAllSystems (pkgs: {
        default = pkgs.mkShell {
          inputsFrom = [ self.packages.${pkgs.stdenv.hostPlatform.system}.zerostrap-git ];
          packages = [
            pkgs.cargo
            pkgs.rustc
          ];
        };
      });

      formatter = forAllSystems (pkgs: pkgs.nixfmt);
    };
}
